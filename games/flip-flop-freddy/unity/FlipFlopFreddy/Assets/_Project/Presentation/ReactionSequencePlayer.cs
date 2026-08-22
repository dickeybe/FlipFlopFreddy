using System;
using System.Collections;
using System.Collections.Generic;
using FlipFlopFreddy.Domain;
using UnityEngine;

namespace FlipFlopFreddy.Unity
{
    /// <summary>
    /// Plays Freddy reactions for an ordered domain-event list, strictly in sequence order.
    /// Each event is presented exactly once. Reports completion when the full sequence finishes.
    /// Supports cancellation (restart) and an immediate test mode via ReactionSettings.
    /// Presentation-only: never mutates or reinterprets domain state (ADR-0002).
    /// </summary>
    public sealed class ReactionSequencePlayer : MonoBehaviour
    {
        [SerializeField] private FreddyView freddyView;
        [SerializeField] private ReactionSettings settings = ReactionSettings.Default;
        private Coroutine activeSequence;
        private bool isPlaying;

        /// <summary>Raised when each event's reaction is actually presented, in sequence order.</summary>
        public event Action<DomainEvent, FreddyReaction> ReactionPresented;

        /// <summary>Raised once when the full sequence completes (never on cancellation).</summary>
        public event Action SequenceCompleted;

        public bool IsPlaying => isPlaying;

        /// <summary>
        /// Explicit configuration API for tests/builder. Serialized references persist in scene/prefab.
        /// </summary>
        public void Configure(FreddyView view, ReactionSettings reactionSettings = null)
        {
            freddyView = view ?? throw new ArgumentNullException(nameof(view));
            settings = reactionSettings ?? ReactionSettings.Default;
            settings.Validate();
        }

        /// <summary>
        /// Plays reactions for the given ordered events. Any active sequence is cancelled first,
        /// so a new command can never double-present events. Completion is reported via
        /// SequenceCompleted; subscribers may also await via the returned coroutine handle pattern.
        /// </summary>
        public void Play(IReadOnlyList<DomainEvent> events)
        {
            if (freddyView == null)
                throw new InvalidOperationException("ReactionSequencePlayer must be configured before Play.");
            if (events == null) throw new ArgumentNullException(nameof(events));

            Cancel();
            activeSequence = StartCoroutine(PlayRoutine(events));
        }

        /// <summary>
        /// Cancels any active sequence: coroutine stopped, playing flag cleared, no completion
        /// signal raised. FreddyView state is left to the caller (restart resets it to Idle).
        /// </summary>
        public void Cancel()
        {
            if (activeSequence != null)
            {
                StopCoroutine(activeSequence);
                activeSequence = null;
            }
            isPlaying = false;
        }

        private IEnumerator PlayRoutine(IReadOnlyList<DomainEvent> events)
        {
            isPlaying = true;

            // Deliberately yield one frame before presenting so the coroutine never finishes
            // synchronously: Play() must assign activeSequence before the routine can complete,
            // keeping IsPlaying, cancellation, completion, and replay semantics correct even
            // when every configured duration is zero (immediate test mode).
            yield return null;

            foreach (var domainEvent in events)
            {
                var reaction = ReactionMap.Map(domainEvent);
                freddyView.ShowReaction(reaction);
                ReactionPresented?.Invoke(domainEvent, reaction);

                var duration = settings.DurationFor(reaction);
                if (duration > 0f)
                    yield return new WaitForSeconds(duration);
            }

            isPlaying = false;
            activeSequence = null;
            SequenceCompleted?.Invoke();
        }
    }
}
