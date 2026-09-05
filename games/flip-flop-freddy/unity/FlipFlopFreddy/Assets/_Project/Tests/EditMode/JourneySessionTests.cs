using System;
using FlipFlopFreddy.Domain;
using NUnit.Framework;

namespace FlipFlopFreddy.Domain.Tests
{
    public sealed class JourneySessionTests
    {
        [Test] public void PreviewRejectsInputWithoutCost()
        {
            var s = new JourneySession();
            Assert.That(s.Flip(0, 1), Is.EqualTo(JourneyFlipResult.Rejected));
            Assert.That(s.RemainingFlips, Is.EqualTo(5));
            Assert.That(s.IsRevealed(0, 1), Is.False);
            Assert.That(s.CompletePreview(), Is.True);
            Assert.That(s.CompletePreview(), Is.False);
        }
        [Test] public void MissSpendsFlipButDoesNotMove()
        {
            var s = Ready();
            Assert.That(s.Flip(0, 0), Is.EqualTo(JourneyFlipResult.Miss));
            Assert.That(s.CompletedRows, Is.Zero);
            Assert.That(s.CurrentLane, Is.EqualTo(1));
            Assert.That(s.RemainingFlips, Is.EqualTo(4));
            Assert.That(s.IsRevealed(0, 0), Is.True);
            Assert.That(s.Flip(0, 0), Is.EqualTo(JourneyFlipResult.Rejected));
            Assert.That(s.RemainingFlips, Is.EqualTo(4));
        }
        [Test] public void SafeFlipMovesOnlyToNextRow()
        {
            var s = Ready();
            Assert.That(s.Flip(1, 0), Is.EqualTo(JourneyFlipResult.Rejected));
            Assert.That(s.Flip(0, 1), Is.EqualTo(JourneyFlipResult.Safe));
            Assert.That(s.CompletedRows, Is.EqualTo(1));
            Assert.That(s.Flip(0, 2), Is.EqualTo(JourneyFlipResult.Rejected));
            Assert.That(s.Flip(1, 0), Is.EqualTo(JourneyFlipResult.Safe));
            Assert.That(s.CurrentLane, Is.Zero);
        }
        [TestCase(-1, 0)] [TestCase(0, -1)] [TestCase(0, 3)] [TestCase(99, 1)]
        public void InvalidCoordinatesDoNotSpend(int row, int lane)
        {
            var s = Ready();
            Assert.That(s.Flip(row, lane), Is.EqualTo(JourneyFlipResult.Rejected));
            Assert.That(s.RemainingFlips, Is.EqualTo(5));
        }
        [Test] public void LastFlipWinBeatsLoss()
        {
            var s = Ready(); s.Flip(0, 0); s.Flip(0, 2);
            s.Flip(0, 1); s.Flip(1, 0);
            Assert.That(s.Flip(2, 2), Is.EqualTo(JourneyFlipResult.Won));
            Assert.That(s.RemainingFlips, Is.Zero);
            Assert.That(s.Phase, Is.EqualTo(JourneyPhase.Won));
            Assert.That(s.TotalScore, Is.EqualTo(100));
        }
        [Test] public void ExhaustionLosesAndBlocksFurtherInput()
        {
            var s = Ready(); s.Flip(0, 0); s.Flip(0, 2); s.Flip(0, 1); s.Flip(1, 1);
            Assert.That(s.Flip(1, 2), Is.EqualTo(JourneyFlipResult.Lost));
            Assert.That(s.Flip(1, 0), Is.EqualTo(JourneyFlipResult.Rejected));
            Assert.That(s.NextRound(), Is.False);
            Assert.That(s.TotalScore, Is.Zero);
        }
        [Test] public void RetryClearsRevealsAndPosition()
        {
            var s = Ready(); s.Flip(0, 1);
            Assert.That(s.RetryRound(), Is.True);
            Assert.That(s.Phase, Is.EqualTo(JourneyPhase.Preview));
            Assert.That(s.CompletedRows, Is.Zero);
            Assert.That(s.RemainingFlips, Is.EqualTo(5));
            Assert.That(s.IsRevealed(0, 1), Is.False);
        }
        [Test] public void ThreeSolvableRoundsProduceGoldAndCannotFarmScore()
        {
            var s = new JourneySession();
            for (var i = 0; i < 3; i++)
            {
                s.CompletePreview(); Win(s);
                var score = s.TotalScore;
                Assert.That(s.RetryRound(), Is.False);
                Assert.That(s.Flip(0, 1), Is.EqualTo(JourneyFlipResult.Rejected));
                Assert.That(s.TotalScore, Is.EqualTo(score));
                Assert.That(s.NextRound(), Is.EqualTo(i < 2));
            }
            Assert.That(s.SetComplete, Is.True);
            Assert.That(s.TotalScore, Is.EqualTo(400));
            Assert.That(s.Rank, Is.EqualTo("GOLD"));
            s.RestartSet();
            Assert.That(s.TotalScore, Is.Zero);
            Assert.That(s.RoundIndex, Is.Zero);
            Assert.That(s.SetComplete, Is.False);
        }
        [Test] public void RetryPreservesPriorRoundScore()
        {
            var s = Ready(); Win(s); s.NextRound(); s.CompletePreview(); s.Flip(0, 1);
            s.RetryRound(); Assert.That(s.TotalScore, Is.EqualTo(150));
            Assert.That(s.RoundIndex, Is.EqualTo(1));
        }
        [Test] public void ReplayMatchesEveryStep()
        {
            var a = Ready(); var b = Ready();
            var rows = new[] { 0, 0, 0, 1, 2 }; var lanes = new[] { 0, 0, 1, 0, 2 };
            for (var i = 0; i < rows.Length; i++)
            {
                Assert.That(a.Flip(rows[i], lanes[i]), Is.EqualTo(b.Flip(rows[i], lanes[i])));
                Assert.That(a.Phase, Is.EqualTo(b.Phase));
                Assert.That(a.RemainingFlips, Is.EqualTo(b.RemainingFlips));
                Assert.That(a.CompletedRows, Is.EqualTo(b.CompletedRows));
                Assert.That(a.CurrentLane, Is.EqualTo(b.CurrentLane));
                Assert.That(a.TotalScore, Is.EqualTo(b.TotalScore));
                for (var r = 0; r < a.Round.Rows; r++) for (var l = 0; l < 3; l++)
                    Assert.That(a.IsRevealed(r, l), Is.EqualTo(b.IsRevealed(r, l)));
            }
        }
        [Test] public void AuthoredRouteIsDefensivelyCopiedAndValidated()
        {
            var lanes = new[] { 1 }; var r = new JourneyRound("test", lanes, 1, 1); lanes[0] = 2;
            Assert.That(r.SafeLane(0), Is.EqualTo(1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new JourneyRound("bad", new[] { 3 }, 1, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new JourneyRound("bad", new[] { 1 }, 0, 1));
        }
        private static JourneySession Ready() { var s = new JourneySession(); s.CompletePreview(); return s; }
        private static void Win(JourneySession s)
        {
            while (s.Phase == JourneyPhase.Playing) s.Flip(s.CompletedRows, s.Round.SafeLane(s.CompletedRows));
        }
    }
}
