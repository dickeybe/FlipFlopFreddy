using System;
using System.Collections.Generic;

namespace FlipFlopFreddy.Domain
{
    public sealed class CommandResult
    {
        private readonly DomainEvent[] events;

        private CommandResult(PuzzleState state, bool accepted, CommandRejection rejection, IReadOnlyList<DomainEvent> events)
        {
            State = state ?? throw new ArgumentNullException(nameof(state));
            Accepted = accepted;
            Rejection = rejection;
            this.events = new DomainEvent[events.Count];
            for (var i = 0; i < events.Count; i++) this.events[i] = events[i];
        }

        public PuzzleState State { get; }
        public bool Accepted { get; }
        public CommandRejection Rejection { get; }
        public IReadOnlyList<DomainEvent> Events => events;

        internal static CommandResult Accept(PuzzleState state, params DomainEvent[] events) =>
            new CommandResult(state, true, CommandRejection.None, events);

        internal static CommandResult Accept(PuzzleState state, IReadOnlyList<DomainEvent> events) =>
            new CommandResult(state, true, CommandRejection.None, events);

        internal static CommandResult Reject(PuzzleState state, CommandRejection rejection) =>
            new CommandResult(state, false, rejection, Array.Empty<DomainEvent>());
    }
}
