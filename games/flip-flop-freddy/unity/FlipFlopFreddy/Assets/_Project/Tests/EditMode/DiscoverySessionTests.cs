using FlipFlopFreddy.Domain;
using NUnit.Framework;

namespace FlipFlopFreddy.Tests
{
    public sealed class DiscoverySessionTests
    {
        private static DiscoverySession At(int round)
        {
            var s = new DiscoverySession();
            for (int i=0;i<round;i++) { s.Start(); while(s.Phase == DiscoveryPhase.Playing) { var r=s.CompletedRows; if(s.Round.Effect(r,1)==DiscoveryEffect.Water) { s.Flip(r,0); s.Flip(r,2); } s.Flip(r,1); } Assert.That(s.NextRound(),Is.True); }
            s.Start(); return s;
        }
        [TestCase(0,3)] [TestCase(1,1)] [TestCase(2,0)]
        public void MinimalWitnessWins(int round,int flips)
        {
            var s=At(round);
            while(s.Phase==DiscoveryPhase.Playing) { var r=s.CompletedRows; if(s.Round.Effect(r,1)==DiscoveryEffect.Water) s.Flip(r,s.Round.Effect(r,0)==DiscoveryEffect.Plank ? 0:2); s.Flip(r,1); }
            Assert.That(s.Phase,Is.EqualTo(DiscoveryPhase.Won)); Assert.That(s.RemainingFlips,Is.EqualTo(flips)); Assert.That(s.Planks,Is.Zero);
        }
        [TestCase(1,0)] [TestCase(1,2)] [TestCase(2,0)] [TestCase(2,2)]
        public void BothSupplyOrdersWin(int round,int first)
        {
            var s=At(round);
            while(s.Phase==DiscoveryPhase.Playing) { var r=s.CompletedRows; if(s.Round.Hint(r)==DiscoveryHint.Supplies) { s.Flip(r,first); s.Flip(r,2-first); } s.Flip(r,1); }
            Assert.That(s.Phase,Is.EqualTo(DiscoveryPhase.Won)); Assert.That(s.RemainingFlips,Is.EqualTo(2));
        }
        [Test] public void BlockedWaterDoesNotSpendOrReveal()
        {
            var s=At(1); s.Flip(0,1); var n=s.RemainingFlips;
            var result=s.Flip(1,1); Assert.That(result.Rejection,Is.EqualTo(DiscoveryRejection.BlockedWater));
            Assert.That(s.RemainingFlips,Is.EqualTo(n)); Assert.That(s.IsRevealed(1,1),Is.False);
            Assert.That(s.Flip(1,0).PlankDelta,Is.EqualTo(1)); Assert.That(s.Flip(1,1).PlankDelta,Is.EqualTo(-1));
        }
        [Test] public void EffectsResolveBeforeLossAndExitBeforeLoss()
        {
            var E=DiscoveryEffect.Energy; var H=DiscoveryEffect.Hazard; var D=DiscoveryEffect.Dry;
            var round=new DiscoveryRound("Edge",1,new[,]{{E,D,H}});
            var s=new DiscoverySession(round); s.Start(); Assert.That(s.Flip(0,0).FlipDelta,Is.EqualTo(1)); Assert.That(s.RemainingFlips,Is.EqualTo(2));
            s.RetryRound(); s.Start(); Assert.That(s.Flip(0,2).Phase,Is.EqualTo(DiscoveryPhase.Lost)); Assert.That(s.RemainingFlips,Is.Zero);
            Assert.That(s.Flip(0,0).Accepted,Is.False);
            s.RetryRound(); s.Start(); Assert.That(s.Flip(0,1).Phase,Is.EqualTo(DiscoveryPhase.Won)); Assert.That(s.RemainingFlips,Is.Zero);
        }
        [Test] public void GuardsRetryAndRestartDoNotLeakState()
        {
            var s=new DiscoverySession(); Assert.That(s.Flip(0,0).Accepted,Is.False); s.Start();
            Assert.That(s.Flip(1,0).Accepted,Is.False); Assert.That(s.Flip(0,3).Accepted,Is.False);
            s.Flip(0,0); var n=s.RemainingFlips; Assert.That(s.Flip(0,0).Rejection,Is.EqualTo(DiscoveryRejection.AlreadyRevealed)); Assert.That(s.RemainingFlips,Is.EqualTo(n));
            s=At(1); s.Flip(0,1); s.Flip(1,0); s.RetryRound(); Assert.That(s.RoundIndex,Is.EqualTo(1)); Assert.That(s.CompletedRounds,Is.EqualTo(1)); Assert.That(s.Planks,Is.Zero); Assert.That(s.IsRevealed(1,0),Is.False);
            s.RestartSet(); Assert.That(s.RoundIndex,Is.Zero); Assert.That(s.CompletedRounds,Is.Zero); Assert.That(s.RemainingFlips,Is.EqualTo(6)); Assert.That(s.Phase,Is.EqualTo(DiscoveryPhase.Ready));
        }
        [Test] public void ReplayOutcomesAreIdentical()
        {
            var a=At(2); var b=At(2);
            foreach(var lane in new[]{0,2,1,0,2,1,0,1,0,2,1})
            {
                var x=a.Flip(a.CompletedRows,lane); var y=b.Flip(b.CompletedRows,lane);
                Assert.That(y,Is.EqualTo(x)); Assert.That(b.RemainingFlips,Is.EqualTo(a.RemainingFlips)); Assert.That(b.Planks,Is.EqualTo(a.Planks)); Assert.That(b.CompletedRows,Is.EqualTo(a.CompletedRows));
            }
        }
    }
}
