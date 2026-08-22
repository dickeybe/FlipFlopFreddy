using System;
using System.Collections;
using System.Collections.Generic;
using FlipFlopFreddy.Application;
using FlipFlopFreddy.Domain;
using UnityEngine;

namespace FlipFlopFreddy.Unity
{
    /// <summary>
    /// Sequences domain commands and presents returned events in order via ReactionSequencePlayer,
    /// the single authoritative presentation path. Each accepted command's ordered event list is
    /// handed to the player; the presenter awaits sequence completion before HUD updates, terminal
    /// overlay, or input re-enable. Gates input during preview, event presentation, and terminal
    /// states. Requires explicit dependency configuration before use.
    /// </summary>
    public sealed class PuzzlePresenter : MonoBehaviour
    {
        private BoardView boardView;
        private HudView hudView;
        private ReactionSequencePlayer reactionPlayer;
        private FreddyView freddyView;
        private float previewSeconds = 3f;

        private ILevelLoader levelLoader;
        private IPointerInput pointerInput;
        private PuzzleState currentState;
        private bool isConfigured;
        private bool isPresenting;

        public PuzzleState CurrentState => currentState;
        public bool IsInputEnabled => pointerInput != null && pointerInput.IsEnabled;
        public bool IsPresenting => isPresenting;

        /// <summary>
        /// Observation-only hook raised when each DomainEvent is actually presented (driven
        /// synchronously by ReactionSequencePlayer.ReactionPresented). Never used for gating.
        /// </summary>
        public event Action<DomainEvent, long> EventPresented;

        /// <summary>
        /// Explicit dependency configuration. Must be called before StartPuzzle.
        /// reactionDelay is applied to every reaction in the sequence's settings when provided.
        /// </summary>
        public void Configure(BoardView board, HudView hud, ILevelLoader loader, IPointerInput input,
            ReactionSequencePlayer player, FreddyView freddyView, float previewDuration = 3f, float reactionDelay = 0.3f)
        {
            boardView = board ?? throw new ArgumentNullException(nameof(board));
            hudView = hud ?? throw new ArgumentNullException(nameof(hud));
            levelLoader = loader ?? throw new ArgumentNullException(nameof(loader));
            pointerInput = input ?? throw new ArgumentNullException(nameof(input));
            reactionPlayer = player ?? throw new ArgumentNullException(nameof(player));
            this.freddyView = freddyView ?? throw new ArgumentNullException(nameof(freddyView));
            previewSeconds = previewDuration;

            var delay = reactionDelay < 0f ? 0f : reactionDelay;
            var settings = new ReactionSettings(delay, delay, delay, delay, delay, delay, delay, delay);
            reactionPlayer.Configure(this.freddyView, settings);

            reactionPlayer.ReactionPresented += OnReactionPresented;
            reactionPlayer.SequenceCompleted += OnSequenceCompleted;

            pointerInput.PointerPressed += OnPointerPressed;
            pointerInput.IsEnabled = false;
            isConfigured = true;
        }

        private void OnDestroy()
        {
            if (pointerInput != null)
                pointerInput.PointerPressed -= OnPointerPressed;

            if (reactionPlayer != null)
            {
                reactionPlayer.ReactionPresented -= OnReactionPresented;
                reactionPlayer.SequenceCompleted -= OnSequenceCompleted;
            }
        }

        public void StartPuzzle()
        {
            if (!isConfigured)
                throw new InvalidOperationException("PuzzlePresenter must be configured before StartPuzzle.");

            var level = levelLoader.Load();
            var result = PuzzleDomain.Start(new StartPuzzle(level));
            currentState = result.State;

            boardView.BuildBoard(level);
            boardView.SetAllRevealed(true);
            boardView.SetAllInteractable(false);
            hudView.SetFlipCount(currentState.RemainingFlips);
            hudView.HideTerminal();
            hudView.SetRestartCallback(RestartPuzzle);

            SetInputEnabled(false);

            // Present PreviewStarted via the single authoritative path (Idle/no-op, no added delay).
            reactionPlayer.Play(result.Events);

            StartCoroutine(PreviewRoutine());
        }

        public void RestartPuzzle()
        {
            // Stop presenter coroutines (preview routine).
            StopAllCoroutines();

            // Cancel any active reaction sequence.
            if (reactionPlayer != null)
                reactionPlayer.Cancel();

            // Synchronously reset Freddy before the fresh session begins so no stale reaction
            // state or visible key prop can survive past this frame.
            if (freddyView != null)
                freddyView.ResetToIdle();

            // Clear presentation/input state, then start the new preview.
            isPresenting = false;
            SetInputEnabled(false);

            StartPuzzle();
        }

        private void SetInputEnabled(bool enabled)
        {
            if (pointerInput != null)
                pointerInput.IsEnabled = enabled;
        }

        private IEnumerator PreviewRoutine()
        {
            yield return new WaitForSeconds(previewSeconds);

            var result = PuzzleDomain.Execute(currentState, new CompletePreview());
            currentState = result.State;

            // PreviewCompleted (Idle/no-op) is presented before input enables; awaiting the
            // player's completion keeps the single authoritative path.
            isPresenting = true;
            reactionPlayer.Play(result.Events);
        }

        private void OnPointerPressed(Vector2 screenPosition)
        {
            if (!IsInputEnabled || isPresenting) return;
            if (currentState == null || currentState.Status != PuzzleStatus.AwaitingInput) return;

            var panel = boardView.GetPanelAt(screenPosition, Camera.main);
            if (panel == null) return;

            var result = PuzzleDomain.Execute(currentState, new RequestPanelFlip(panel.Coordinate));
            if (!result.Accepted) return;

            currentState = result.State;

            // Input is disabled before playback begins and stays disabled through completion.
            SetInputEnabled(false);
            isPresenting = true;
            reactionPlayer.Play(result.Events);
        }

        /// <summary>
        /// Synchronously applies board presentation and raises EventPresented exactly once per
        /// event, driven by ReactionSequencePlayer.ReactionPresented. PreviewCompleted conceals
        /// all panels here — the single presentation point — so concealment happens exactly once
        /// for both fresh sessions and restarts (which route through StartPuzzle).
        /// </summary>
        private void OnReactionPresented(DomainEvent domainEvent, FreddyReaction reaction)
        {
            if (domainEvent is PanelRevealed revealed)
                boardView.SetPanelRevealed(revealed.Coordinate, true);
            else if (domainEvent is PreviewCompleted)
            {
                boardView.SetAllRevealed(false);
                boardView.SetAllInteractable(true);
            }

            EventPresented?.Invoke(domainEvent, domainEvent.Sequence);
        }

        /// <summary>
        /// Runs once per sequence, after the full reaction sequence completes — including the
        /// terminal PuzzleWon/PuzzleLost reaction — so the terminal overlay appears only after
        /// the terminal Freddy reaction has finished. Input remains disabled throughout.
        /// </summary>
        private void OnSequenceCompleted()
        {
            isPresenting = false;
            hudView.SetFlipCount(currentState.RemainingFlips);

            if (currentState.Status == PuzzleStatus.Won || currentState.Status == PuzzleStatus.Lost)
            {
                boardView.SetAllInteractable(false);
                SetInputEnabled(false);
                hudView.ShowTerminal(currentState.Status == PuzzleStatus.Won);
            }
            else if (currentState.Status == PuzzleStatus.AwaitingInput)
            {
                SetInputEnabled(true);
            }
        }
    }
}
