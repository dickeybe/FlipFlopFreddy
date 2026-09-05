using System;

namespace FlipFlopFreddy.Domain
{
    public enum DiscoveryPhase { Ready, Playing, Won, Lost }
    public enum DiscoveryEffect { Energy, Plank, Hazard, Dry, Water }
    public enum DiscoveryHint { Supplies, Debris }
    public enum DiscoveryRejection { None, NotPlaying, InvalidPanel, AlreadyRevealed, BlockedWater }
    public sealed class DiscoveryRound
    {
        private readonly DiscoveryEffect[,] panels;
        public string Title { get; }
        public int InitialFlips { get; }
        public int Rows => panels.GetLength(0);
        public DiscoveryRound(string title, int flips, DiscoveryEffect[,] layout)
        {
            if (string.IsNullOrWhiteSpace(title) || layout == null || layout.GetLength(0) == 0 || layout.GetLength(1) != 3 || flips < 1) throw new ArgumentException("Invalid discovery round");
            for (int r = 0; r < layout.GetLength(0); r++)
            {
                if (layout[r,1] != DiscoveryEffect.Dry && layout[r,1] != DiscoveryEffect.Water) throw new ArgumentException("Crossing required");
                foreach (var l in new[] {0,2})
                {
                    if (layout[r,l] < DiscoveryEffect.Energy || layout[r,l] > DiscoveryEffect.Hazard) throw new ArgumentException("Cache required");
                    if (layout[r,1] == DiscoveryEffect.Dry && layout[r,l] == DiscoveryEffect.Plank) throw new ArgumentException("Debris cannot contain a plank");
                    if (layout[r,1] == DiscoveryEffect.Water && layout[r,l] == DiscoveryEffect.Hazard) throw new ArgumentException("Water supplies cannot be hazardous");
                }
                if (layout[r,1] == DiscoveryEffect.Water && layout[r,0] != DiscoveryEffect.Plank && layout[r,2] != DiscoveryEffect.Plank) throw new ArgumentException("Water needs local plank");
            }
            Title = title; InitialFlips = flips; panels = (DiscoveryEffect[,])layout.Clone();
        }
        public DiscoveryEffect Effect(int row, int lane) => panels[row,lane];
        public DiscoveryHint Hint(int row) => panels[row,1] == DiscoveryEffect.Water ? DiscoveryHint.Supplies : DiscoveryHint.Debris;
    }
    public readonly struct DiscoveryOutcome
    {
        public DiscoveryRejection Rejection { get; }
        public bool Accepted => Rejection == DiscoveryRejection.None;
        public DiscoveryEffect Effect { get; }
        public int FlipDelta { get; }
        public int PlankDelta { get; }
        public bool Moved { get; }
        public DiscoveryPhase Phase { get; }
        public DiscoveryOutcome(DiscoveryRejection rejection, DiscoveryEffect effect, int flips, int planks, bool moved, DiscoveryPhase phase)
        { Rejection = rejection; Effect = effect; FlipDelta = flips; PlankDelta = planks; Moved = moved; Phase = phase; }
    }
    /// <summary>Authoritative atomic rules; presentation timing has no influence.</summary>
    public sealed class DiscoverySession
    {
        private readonly DiscoveryRound[] rounds;
        private bool[,] revealed;
        public DiscoveryPhase Phase { get; private set; }
        public int RoundIndex { get; private set; }
        public int RoundCount => rounds.Length;
        public DiscoveryRound Round => rounds[RoundIndex];
        public int CompletedRows { get; private set; }
        public int RemainingFlips { get; private set; }
        public int Planks { get; private set; }
        public int CompletedRounds => RoundIndex + (Phase == DiscoveryPhase.Won ? 1 : 0);
        public bool SetComplete => Phase == DiscoveryPhase.Won && RoundIndex == RoundCount - 1;
        public DiscoverySession(params DiscoveryRound[] authored)
        {
            rounds = authored != null && authored.Length > 0 ? (DiscoveryRound[])authored.Clone() : Defaults();
            foreach (var round in rounds) if (round == null) throw new ArgumentException("Null round");
            RetryRound();
        }
        private static DiscoveryRound[] Defaults()
        {
            var E = DiscoveryEffect.Energy; var P = DiscoveryEffect.Plank; var H = DiscoveryEffect.Hazard;
            var D = DiscoveryEffect.Dry; var W = DiscoveryEffect.Water;
            return new[] {
                new DiscoveryRound("First discoveries",6,new[,]{{E,D,H},{H,D,E},{E,D,H}}),
                new DiscoveryRound("Supplies for water",5,new[,]{{E,D,H},{P,W,E},{H,D,E}}),
                new DiscoveryRound("Two bridges",6,new[,]{{H,D,E},{E,W,P},{E,D,H},{P,W,E}})
            };
        }
        public bool Start() { if (Phase != DiscoveryPhase.Ready) return false; Phase = DiscoveryPhase.Playing; return true; }
        public bool IsRevealed(int row, int lane) => row >= 0 && row < Round.Rows && lane >= 0 && lane < 3 && revealed[row,lane];
        public bool CanFlip(int row, int lane) => Phase == DiscoveryPhase.Playing && row == CompletedRows && lane >= 0 && lane < 3 && !IsRevealed(row,lane);
        public DiscoveryOutcome Flip(int row, int lane)
        {
            var rejection = Phase != DiscoveryPhase.Playing ? DiscoveryRejection.NotPlaying :
                row != CompletedRows || row < 0 || row >= Round.Rows || lane < 0 || lane > 2 ? DiscoveryRejection.InvalidPanel :
                revealed[row,lane] ? DiscoveryRejection.AlreadyRevealed : DiscoveryRejection.None;
            if (rejection != DiscoveryRejection.None) return new DiscoveryOutcome(rejection, default, 0, 0, false, Phase);
            var effect = Round.Effect(row,lane);
            if (effect == DiscoveryEffect.Water && Planks == 0) return new DiscoveryOutcome(DiscoveryRejection.BlockedWater, effect,0,0,false,Phase);
            var before = RemainingFlips; var beforePlanks = Planks;
            RemainingFlips--; revealed[row,lane] = true;
            var moved = effect == DiscoveryEffect.Dry || effect == DiscoveryEffect.Water;
            switch (effect)
            {
                case DiscoveryEffect.Energy: RemainingFlips += 2; break;
                case DiscoveryEffect.Plank: Planks++; break;
                case DiscoveryEffect.Hazard: RemainingFlips = Math.Max(0,RemainingFlips-1); break;
                case DiscoveryEffect.Water: Planks--; CompletedRows++; break;
                case DiscoveryEffect.Dry: CompletedRows++; break;
            }
            if (CompletedRows == Round.Rows) Phase = DiscoveryPhase.Won;
            else if (RemainingFlips == 0) Phase = DiscoveryPhase.Lost;
            return new DiscoveryOutcome(DiscoveryRejection.None,effect,RemainingFlips-before,Planks-beforePlanks,moved,Phase);
        }
        public void RetryRound() { Phase = DiscoveryPhase.Ready; CompletedRows = 0; RemainingFlips = Round.InitialFlips; Planks = 0; revealed = new bool[Round.Rows,3]; }
        public bool NextRound() { if (Phase != DiscoveryPhase.Won || SetComplete) return false; RoundIndex++; RetryRound(); return true; }
        public void RestartSet() { RoundIndex = 0; RetryRound(); }
    }
}
