namespace FlipFlopFreddy.Domain
{
    public sealed class PanelFlipRequested : DomainEvent
    {
        public PanelFlipRequested(long sequence, PanelCoordinate coordinate) : base(sequence) => Coordinate = coordinate;
        public PanelCoordinate Coordinate { get; }
    }

    public sealed class FlipSpent : DomainEvent
    {
        public FlipSpent(long sequence, int previous, int current) : base(sequence)
        {
            Previous = previous;
            Current = current;
        }

        public int Previous { get; }
        public int Current { get; }
    }

    public sealed class PanelRevealed : DomainEvent
    {
        public PanelRevealed(long sequence, PanelCoordinate coordinate, PanelContent content) : base(sequence)
        {
            Coordinate = coordinate;
            Content = content;
        }

        public PanelCoordinate Coordinate { get; }
        public PanelContent Content { get; }
    }

    public sealed class ContentEffectApplied : DomainEvent
    {
        public ContentEffectApplied(long sequence, PanelCoordinate coordinate, PanelContent content) : base(sequence)
        {
            Coordinate = coordinate;
            Content = content;
        }

        public PanelCoordinate Coordinate { get; }
        public PanelContent Content { get; }
    }

    public sealed class FlipGranted : DomainEvent
    {
        public FlipGranted(long sequence, int previous, int current, int amount) : base(sequence)
        {
            Previous = previous;
            Current = current;
            Amount = amount;
        }

        public int Previous { get; }
        public int Current { get; }
        public int Amount { get; }
    }

    public sealed class KeyCollected : DomainEvent
    {
        public KeyCollected(long sequence, PanelCoordinate coordinate) : base(sequence) => Coordinate = coordinate;
        public PanelCoordinate Coordinate { get; }
    }

    public sealed class ExitFoundLocked : DomainEvent
    {
        public ExitFoundLocked(long sequence, PanelCoordinate coordinate) : base(sequence) => Coordinate = coordinate;
        public PanelCoordinate Coordinate { get; }
    }

    public sealed class ExitUnlocked : DomainEvent
    {
        public ExitUnlocked(long sequence, PanelCoordinate coordinate) : base(sequence) => Coordinate = coordinate;
        public PanelCoordinate Coordinate { get; }
    }

    public sealed class PuzzleWon : DomainEvent
    {
        public PuzzleWon(long sequence, int remainingFlips) : base(sequence) => RemainingFlips = remainingFlips;
        public int RemainingFlips { get; }
    }

    public sealed class PuzzleLost : DomainEvent
    {
        public PuzzleLost(long sequence) : base(sequence) { }
    }
}
