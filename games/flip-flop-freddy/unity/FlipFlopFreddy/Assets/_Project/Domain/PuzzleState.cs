using System;
using System.Collections.Generic;

namespace FlipFlopFreddy.Domain
{
    public sealed class PuzzleState
    {
        private readonly HashSet<PanelCoordinate> revealed;
        private readonly DomainEvent[] eventHistory;

        internal PuzzleState(
            LevelDefinition level,
            IEnumerable<PanelCoordinate> revealed,
            int remainingFlips,
            bool hasKey,
            PuzzleStatus status,
            long nextEventSequence,
            IReadOnlyList<DomainEvent> eventHistory)
        {
            Level = level ?? throw new ArgumentNullException(nameof(level));
            this.revealed = new HashSet<PanelCoordinate>(revealed ?? throw new ArgumentNullException(nameof(revealed)));
            if (remainingFlips < 0) throw new ArgumentOutOfRangeException(nameof(remainingFlips));
            RemainingFlips = remainingFlips;
            HasKey = hasKey;
            Status = status;
            NextEventSequence = nextEventSequence;
            this.eventHistory = new DomainEvent[eventHistory.Count];
            for (var i = 0; i < eventHistory.Count; i++) this.eventHistory[i] = eventHistory[i];
        }

        public LevelDefinition Level { get; }
        public int RemainingFlips { get; }
        public bool HasKey { get; }
        public PuzzleStatus Status { get; }
        public long NextEventSequence { get; }
        public IReadOnlyList<DomainEvent> EventHistory => eventHistory;
        public int RevealedCount => revealed.Count;

        public PanelVisibility VisibilityAt(PanelCoordinate coordinate)
        {
            if (!Level.BoardSize.Contains(coordinate)) throw new ArgumentOutOfRangeException(nameof(coordinate));
            return revealed.Contains(coordinate) ? PanelVisibility.Revealed : PanelVisibility.Concealed;
        }

        internal PanelCoordinate ExitCoordinate
        {
            get
            {
                for (var y = 0; y < Level.BoardSize.Height; y++)
                for (var x = 0; x < Level.BoardSize.Width; x++)
                {
                    var coordinate = new PanelCoordinate(x, y);
                    if (Level.ContentAt(coordinate) == PanelContent.Exit) return coordinate;
                }
                return default(PanelCoordinate);
            }
        }

        internal PuzzleState With(PuzzleStatus status, int remainingFlips, bool hasKey, IEnumerable<PanelCoordinate> newRevealed, IReadOnlyList<DomainEvent> appendedEvents) =>
            new PuzzleState(Level, Chain(newRevealed), remainingFlips, hasKey, status, NextEventSequence + appendedEvents.Count, Concat(appendedEvents));

        private IEnumerable<PanelCoordinate> Chain(IEnumerable<PanelCoordinate> newRevealed)
        {
            if (newRevealed == null) return revealed;
            var coordinates = new List<PanelCoordinate>(revealed);
            foreach (var coordinate in newRevealed) coordinates.Add(coordinate);
            return coordinates;
        }

        private DomainEvent[] Concat(IReadOnlyList<DomainEvent> appendedEvents)
        {
            var next = new DomainEvent[eventHistory.Length + appendedEvents.Count];
            Array.Copy(eventHistory, next, eventHistory.Length);
            for (var i = 0; i < appendedEvents.Count; i++) next[eventHistory.Length + i] = appendedEvents[i];
            return next;
        }

        internal PuzzleState WithStatus(PuzzleStatus status, DomainEvent appendedEvent) =>
            new PuzzleState(Level, revealed, RemainingFlips, HasKey, status, appendedEvent.Sequence + 1, Append(appendedEvent));

        private DomainEvent[] Append(DomainEvent appendedEvent)
        {
            var next = new DomainEvent[eventHistory.Length + 1];
            Array.Copy(eventHistory, next, eventHistory.Length);
            next[next.Length - 1] = appendedEvent;
            return next;
        }
    }
}
