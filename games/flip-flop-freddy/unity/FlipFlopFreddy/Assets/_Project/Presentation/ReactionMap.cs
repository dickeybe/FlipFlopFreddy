using System;
using System.Collections.Generic;
using FlipFlopFreddy.Domain;

namespace FlipFlopFreddy.Unity
{
    /// <summary>
    /// Distinct placeholder reaction kinds for Freddy. Presentation-only; carries no domain meaning.
    /// </summary>
    public enum FreddyReaction
    {
        Idle,
        FlipAnticipation,
        EmptyReaction,
        ExtraFlipReaction,
        KeyReaction,
        LockedExitReaction,
        ExitUnlockedReaction,
        WinCelebration,
        LossReaction
    }

    /// <summary>
    /// Total mapping from every DomainEvent type to a Freddy reaction. The mapping is explicit and
    /// exhaustive: preview events map to Idle/no-op, and unknown event types fail loudly so future
    /// domain events can never be silently skipped. Presentation never mutates or reinterprets
    /// domain state (ADR-0002); this mapping only reads event type and payload.
    /// </summary>
    public static class ReactionMap
    {
        /// <summary>
        /// Maps a domain event to its Freddy reaction. Throws for unmapped event types.
        /// </summary>
        public static FreddyReaction Map(DomainEvent domainEvent)
        {
            if (domainEvent == null) throw new ArgumentNullException(nameof(domainEvent));

            // Preview events: explicit Idle/no-op; they add no delay to the configured preview.
            if (domainEvent is PreviewStarted) return FreddyReaction.Idle;
            if (domainEvent is PreviewCompleted) return FreddyReaction.Idle;

            // Flip lifecycle: anticipation before resolution; bookkeeping events are no-ops.
            if (domainEvent is PanelFlipRequested) return FreddyReaction.FlipAnticipation;
            if (domainEvent is FlipSpent) return FreddyReaction.Idle;
            if (domainEvent is FlipGranted) return FreddyReaction.Idle;

            // Content reveal: distinct reaction per content type. The effect-application
            // bookkeeping event is an explicit no-op so Freddy reacts once per reveal.
            if (domainEvent is PanelRevealed revealed) return MapContent(revealed.Content);
            if (domainEvent is ContentEffectApplied) return FreddyReaction.Idle;

            // Objective and terminal events.
            if (domainEvent is KeyCollected) return FreddyReaction.KeyReaction;
            if (domainEvent is ExitFoundLocked) return FreddyReaction.LockedExitReaction;
            if (domainEvent is ExitUnlocked) return FreddyReaction.ExitUnlockedReaction;
            if (domainEvent is PuzzleWon) return FreddyReaction.WinCelebration;
            if (domainEvent is PuzzleLost) return FreddyReaction.LossReaction;

            throw new InvalidOperationException(
                $"No Freddy reaction mapped for domain event type {domainEvent.GetType().Name}. " +
                "Add an explicit mapping in ReactionMap so the event is never silently skipped.");
        }

        private static FreddyReaction MapContent(PanelContent content)
        {
            switch (content)
            {
                case PanelContent.Empty: return FreddyReaction.EmptyReaction;
                case PanelContent.ExtraFlip: return FreddyReaction.ExtraFlipReaction;
                case PanelContent.Key: return FreddyReaction.KeyReaction;
                case PanelContent.Exit: return FreddyReaction.LockedExitReaction;
                default: throw new ArgumentOutOfRangeException(nameof(content), content, "Unknown panel content.");
            }
        }

        /// <summary>
        /// All DomainEvent types known to the domain assembly. Used by coverage tests to prove
        /// the mapping is total.
        /// </summary>
        public static IReadOnlyList<Type> KnownEventTypes => new[]
        {
            typeof(PreviewStarted),
            typeof(PreviewCompleted),
            typeof(PanelFlipRequested),
            typeof(FlipSpent),
            typeof(PanelRevealed),
            typeof(ContentEffectApplied),
            typeof(FlipGranted),
            typeof(KeyCollected),
            typeof(ExitFoundLocked),
            typeof(ExitUnlocked),
            typeof(PuzzleWon),
            typeof(PuzzleLost)
        };
    }
}
