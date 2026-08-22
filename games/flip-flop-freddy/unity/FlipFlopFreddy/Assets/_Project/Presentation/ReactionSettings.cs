using System;
using UnityEngine;

namespace FlipFlopFreddy.Unity
{
    /// <summary>
    /// Configurable reaction timing. Presentation configuration only; domain state never reads this.
    /// An immediate test mode collapses all durations to zero while preserving reaction order and states.
    /// </summary>
    [Serializable]
    public sealed class ReactionSettings
    {
        [SerializeField, Min(0f)] private float anticipationSeconds = 0.15f;
        [SerializeField, Min(0f)] private float emptyReactionSeconds = 0.4f;
        [SerializeField, Min(0f)] private float extraFlipReactionSeconds = 0.5f;
        [SerializeField, Min(0f)] private float keyReactionSeconds = 0.6f;
        [SerializeField, Min(0f)] private float lockedExitReactionSeconds = 0.5f;
        [SerializeField, Min(0f)] private float exitUnlockedReactionSeconds = 0.5f;
        [SerializeField, Min(0f)] private float winCelebrationSeconds = 1.2f;
        [SerializeField, Min(0f)] private float lossReactionSeconds = 1.0f;
        [SerializeField] private bool immediate;

        public float AnticipationSeconds => immediate ? 0f : anticipationSeconds;
        public float EmptyReactionSeconds => immediate ? 0f : emptyReactionSeconds;
        public float ExtraFlipReactionSeconds => immediate ? 0f : extraFlipReactionSeconds;
        public float KeyReactionSeconds => immediate ? 0f : keyReactionSeconds;
        public float LockedExitReactionSeconds => immediate ? 0f : lockedExitReactionSeconds;
        public float ExitUnlockedReactionSeconds => immediate ? 0f : exitUnlockedReactionSeconds;
        public float WinCelebrationSeconds => immediate ? 0f : winCelebrationSeconds;
        public float LossReactionSeconds => immediate ? 0f : lossReactionSeconds;

        /// <summary>When true, every reaction completes immediately. Order and states are unchanged.</summary>
        public bool Immediate => immediate;

        /// <summary>Parameterless constructor for serialization; uses default durations.</summary>
        public ReactionSettings() { }

        /// <summary>
        /// Creates settings with explicit durations and immediate-mode flag.
        /// Throws for any negative duration.
        /// </summary>
        public ReactionSettings(
            float anticipationSeconds,
            float emptyReactionSeconds,
            float extraFlipReactionSeconds,
            float keyReactionSeconds,
            float lockedExitReactionSeconds,
            float exitUnlockedReactionSeconds,
            float winCelebrationSeconds,
            float lossReactionSeconds,
            bool immediate = false)
        {
            if (anticipationSeconds < 0f) throw new ArgumentOutOfRangeException(nameof(anticipationSeconds), anticipationSeconds, "Duration must be non-negative.");
            if (emptyReactionSeconds < 0f) throw new ArgumentOutOfRangeException(nameof(emptyReactionSeconds), emptyReactionSeconds, "Duration must be non-negative.");
            if (extraFlipReactionSeconds < 0f) throw new ArgumentOutOfRangeException(nameof(extraFlipReactionSeconds), extraFlipReactionSeconds, "Duration must be non-negative.");
            if (keyReactionSeconds < 0f) throw new ArgumentOutOfRangeException(nameof(keyReactionSeconds), keyReactionSeconds, "Duration must be non-negative.");
            if (lockedExitReactionSeconds < 0f) throw new ArgumentOutOfRangeException(nameof(lockedExitReactionSeconds), lockedExitReactionSeconds, "Duration must be non-negative.");
            if (exitUnlockedReactionSeconds < 0f) throw new ArgumentOutOfRangeException(nameof(exitUnlockedReactionSeconds), exitUnlockedReactionSeconds, "Duration must be non-negative.");
            if (winCelebrationSeconds < 0f) throw new ArgumentOutOfRangeException(nameof(winCelebrationSeconds), winCelebrationSeconds, "Duration must be non-negative.");
            if (lossReactionSeconds < 0f) throw new ArgumentOutOfRangeException(nameof(lossReactionSeconds), lossReactionSeconds, "Duration must be non-negative.");

            this.anticipationSeconds = anticipationSeconds;
            this.emptyReactionSeconds = emptyReactionSeconds;
            this.extraFlipReactionSeconds = extraFlipReactionSeconds;
            this.keyReactionSeconds = keyReactionSeconds;
            this.lockedExitReactionSeconds = lockedExitReactionSeconds;
            this.exitUnlockedReactionSeconds = exitUnlockedReactionSeconds;
            this.winCelebrationSeconds = winCelebrationSeconds;
            this.lossReactionSeconds = lossReactionSeconds;
            this.immediate = immediate;
        }

        public static ReactionSettings Default => new ReactionSettings();

        /// <summary>Settings with all durations zeroed for accelerated tests.</summary>
        public static ReactionSettings ImmediateMode => new ReactionSettings { immediate = true };

        /// <summary>
        /// Resolves the configured duration for a reaction kind. Zero-duration reactions still
        /// transition through their state; only the wait is skipped.
        /// </summary>
        public float DurationFor(FreddyReaction reaction)
        {
            switch (reaction)
            {
                case FreddyReaction.Idle: return 0f;
                case FreddyReaction.FlipAnticipation: return AnticipationSeconds;
                case FreddyReaction.EmptyReaction: return EmptyReactionSeconds;
                case FreddyReaction.ExtraFlipReaction: return ExtraFlipReactionSeconds;
                case FreddyReaction.KeyReaction: return KeyReactionSeconds;
                case FreddyReaction.LockedExitReaction: return LockedExitReactionSeconds;
                case FreddyReaction.ExitUnlockedReaction: return ExitUnlockedReactionSeconds;
                case FreddyReaction.WinCelebration: return WinCelebrationSeconds;
                case FreddyReaction.LossReaction: return LossReactionSeconds;
                default: throw new ArgumentOutOfRangeException(nameof(reaction), reaction, "Unknown reaction kind.");
            }
        }

        /// <summary>Validates that all durations are non-negative.</summary>
        public void Validate()
        {
            if (anticipationSeconds < 0f || emptyReactionSeconds < 0f || extraFlipReactionSeconds < 0f
                || keyReactionSeconds < 0f || lockedExitReactionSeconds < 0f || exitUnlockedReactionSeconds < 0f
                || winCelebrationSeconds < 0f || lossReactionSeconds < 0f)
                throw new InvalidOperationException("ReactionSettings durations must be non-negative.");
        }
    }
}
