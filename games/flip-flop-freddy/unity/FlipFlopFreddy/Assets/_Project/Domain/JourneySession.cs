using System;

namespace FlipFlopFreddy.Domain
{
    public enum JourneyPhase { Preview, Playing, Won, Lost }
    public enum JourneyFlipResult { Rejected, Safe, Miss, Won, Lost }

    /// <summary>Immutable authored route. No Unity types, clocks, randomness or filesystem access.</summary>
    public sealed class JourneyRound
    {
        private readonly int[] lanes;
        public JourneyRound(string title, int[] safeLanes, int flips, int previewSeconds)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title required.", nameof(title));
            if (safeLanes == null || safeLanes.Length == 0) throw new ArgumentException("Route required.", nameof(safeLanes));
            if (flips < safeLanes.Length) throw new ArgumentOutOfRangeException(nameof(flips), "Route must be solvable.");
            if (previewSeconds < 1) throw new ArgumentOutOfRangeException(nameof(previewSeconds));
            lanes = (int[])safeLanes.Clone();
            foreach (var lane in lanes)
                if (lane < 0 || lane >= 3) throw new ArgumentOutOfRangeException(nameof(safeLanes));
            Title = title; InitialFlips = flips; PreviewSeconds = previewSeconds;
        }
        public string Title { get; }
        public int Rows => lanes.Length;
        public int InitialFlips { get; }
        public int PreviewSeconds { get; }
        public int SafeLane(int row) => lanes[row];
    }

    /// <summary>Authoritative in-session journey and scoring. Only accepted flips spend resources.</summary>
    public sealed class JourneySession
    {
        private readonly JourneyRound[] rounds;
        private bool[,] revealed;
        private readonly int[] scores;
        public JourneySession() : this(new[]
        {
            new JourneyRound("First crossing", new[] { 1, 0, 2 }, 5, 6),
            new JourneyRound("Island hop", new[] { 0, 2, 1, 2 }, 5, 6),
            new JourneyRound("The long way home", new[] { 2, 0, 1, 0, 2 }, 6, 7)
        }) { }

        public JourneySession(JourneyRound[] authoredRounds)
        {
            if (authoredRounds == null || authoredRounds.Length == 0) throw new ArgumentException("Rounds required.");
            rounds = (JourneyRound[])authoredRounds.Clone();
            foreach (var round in rounds) if (round == null) throw new ArgumentException("Null round.");
            scores = new int[rounds.Length];
            ResetRound();
        }
        public int RoundIndex { get; private set; }
        public int RoundCount => rounds.Length;
        public JourneyRound Round => rounds[RoundIndex];
        public JourneyPhase Phase { get; private set; }
        public int CompletedRows { get; private set; }
        public int RemainingFlips { get; private set; }
        public int CurrentLane { get; private set; }
        public bool SetComplete => RoundIndex == RoundCount - 1 && Phase == JourneyPhase.Won;
        public int TotalScore { get { var sum = 0; foreach (var score in scores) sum += score; return sum; } }
        public int MaximumScore { get { var sum = 0; foreach (var round in rounds) sum += 100 + 25 * (round.InitialFlips - round.Rows); return sum; } }
        public string Rank => TotalScore >= MaximumScore ? "GOLD" : TotalScore * 8 >= MaximumScore * 7 ? "SILVER" : "BRONZE";

        public bool IsRevealed(int row, int lane) => row >= 0 && row < Round.Rows && lane >= 0 && lane < 3 && revealed[row, lane];
        public bool CanFlip(int row, int lane) => Phase == JourneyPhase.Playing && row == CompletedRows &&
            row < Round.Rows && lane >= 0 && lane < 3 && !IsRevealed(row, lane);

        public bool CompletePreview()
        {
            if (Phase != JourneyPhase.Preview) return false;
            Phase = JourneyPhase.Playing;
            return true;
        }

        public JourneyFlipResult Flip(int row, int lane)
        {
            if (!CanFlip(row, lane)) return JourneyFlipResult.Rejected;
            revealed[row, lane] = true;
            RemainingFlips--;
            var safe = Round.SafeLane(row) == lane;
            if (safe) { CompletedRows++; CurrentLane = lane; }
            if (CompletedRows == Round.Rows)
            {
                Phase = JourneyPhase.Won;
                scores[RoundIndex] = 100 + 25 * RemainingFlips;
                return JourneyFlipResult.Won;
            }
            if (RemainingFlips == 0) { Phase = JourneyPhase.Lost; return JourneyFlipResult.Lost; }
            return safe ? JourneyFlipResult.Safe : JourneyFlipResult.Miss;
        }

        public bool NextRound()
        {
            if (Phase != JourneyPhase.Won || SetComplete) return false;
            RoundIndex++;
            ResetRound();
            return true;
        }
        public bool RetryRound()
        {
            if (Phase == JourneyPhase.Won) return false;
            ResetRound();
            return true;
        }
        public void RestartSet()
        {
            Array.Clear(scores, 0, scores.Length);
            RoundIndex = 0;
            ResetRound();
        }
        private void ResetRound()
        {
            revealed = new bool[Round.Rows, 3];
            CompletedRows = 0; CurrentLane = 1;
            RemainingFlips = Round.InitialFlips;
            Phase = JourneyPhase.Preview;
        }
    }
}
