using System;
using UnityEngine;
using UnityEngine.UI;

namespace FlipFlopFreddy.Unity
{
    /// <summary>
    /// Freddy placeholder view. Shows distinct temporary visual states per reaction using only
    /// primitive/UGUI placeholder visuals — no purchased art, audio, or external assets.
    /// Presentation-only: it never reads, mutates, or reinterprets domain state (ADR-0002).
    /// </summary>
    public sealed class FreddyView : MonoBehaviour
    {
        [SerializeField] private Image bodyImage;
        [SerializeField] private Text stateLabel;
        [SerializeField] private GameObject keyProp;
        [SerializeField] private Animator freddyAnimator;
        [SerializeField] private GameObject freddyModelRoot;

        private FreddyReaction currentReaction = FreddyReaction.Idle;

        public FreddyReaction CurrentReaction => currentReaction;
        public bool IsConfigured => bodyImage != null && stateLabel != null;
        public bool IsKeyPropVisible => keyProp != null && keyProp.activeSelf;
        public bool HasAnimatedCharacter => freddyAnimator != null;

        /// <summary>
        /// Explicit configuration API for tests/builder. Serialized references persist in scene/prefab.
        /// Placeholder behavior is unchanged and remains the fallback when no 3D character is configured.
        /// </summary>
        public void Configure(Image body, Text label, GameObject keyPlaceholder = null)
        {
            bodyImage = body ?? throw new ArgumentNullException(nameof(body));
            stateLabel = label ?? throw new ArgumentNullException(nameof(label));
            keyProp = keyPlaceholder;
        }

        /// <summary>
        /// Configures the optional animated 3D Freddy character. When set, reactions drive the
        /// Animator states; the UGUI placeholder remains configured as a fallback and is not
        /// removed. Passing null animator clears the animated character.
        /// </summary>
        public void ConfigureAnimatedCharacter(Animator animator, GameObject modelRoot = null)
        {
            freddyAnimator = animator;
            freddyModelRoot = modelRoot;
        }

        /// <summary>
        /// Shows the placeholder state for a reaction. Distinct color, label, and scale per state
        /// so every reaction is visually distinguishable. When an animated character is configured,
        /// the corresponding animation state is also triggered.
        /// </summary>
        public void ShowReaction(FreddyReaction reaction)
        {
            if (!IsConfigured)
                throw new InvalidOperationException("FreddyView must be configured before ShowReaction.");

            currentReaction = reaction;
            ApplyVisuals(reaction);
            ApplyAnimation(reaction);
        }

        /// <summary>
        /// Resets every Freddy/reaction state: back to Idle, key prop hidden, neutral visuals.
        /// Called on restart so no stale reaction state survives.
        /// </summary>
        public void ResetToIdle()
        {
            currentReaction = FreddyReaction.Idle;
            if (keyProp != null) keyProp.SetActive(false);
            if (IsConfigured) ApplyVisuals(FreddyReaction.Idle);
            ApplyAnimation(FreddyReaction.Idle);
        }

        private void ApplyAnimation(FreddyReaction reaction)
        {
            if (freddyAnimator == null) return;
            freddyAnimator.Play(AnimationStateFor(reaction), 0, 0f);
        }

        /// <summary>
        /// Maps every FreddyReaction to its Animator state name. Total mapping; unknown reactions throw.
        /// </summary>
        public static string AnimationStateFor(FreddyReaction reaction)
        {
            switch (reaction)
            {
                case FreddyReaction.Idle: return "Freddy_Idle";
                case FreddyReaction.FlipAnticipation: return "Freddy_Anticipation";
                case FreddyReaction.EmptyReaction: return "Freddy_Empty";
                case FreddyReaction.ExtraFlipReaction: return "Freddy_ExtraFlip";
                case FreddyReaction.KeyReaction: return "Freddy_Key";
                case FreddyReaction.LockedExitReaction: return "Freddy_Locked";
                case FreddyReaction.ExitUnlockedReaction: return "Freddy_Unlocked";
                case FreddyReaction.WinCelebration: return "Freddy_Win";
                case FreddyReaction.LossReaction: return "Freddy_Loss";
                default: throw new ArgumentOutOfRangeException(nameof(reaction), reaction, "Unknown reaction.");
            }
        }

        private void ApplyVisuals(FreddyReaction reaction)
        {
            stateLabel.text = LabelFor(reaction);
            bodyImage.color = ColorFor(reaction);

            var rect = bodyImage.rectTransform;
            if (rect != null)
                rect.localScale = ScaleFor(reaction);

            // The key placeholder prop is visible only while the Key reaction is shown.
            if (keyProp != null)
                keyProp.SetActive(reaction == FreddyReaction.KeyReaction);
        }

        private static string LabelFor(FreddyReaction reaction)
        {
            switch (reaction)
            {
                case FreddyReaction.Idle: return "Idle";
                case FreddyReaction.FlipAnticipation: return "...";
                case FreddyReaction.EmptyReaction: return "Meh";
                case FreddyReaction.ExtraFlipReaction: return "+Flip!";
                case FreddyReaction.KeyReaction: return "KEY!";
                case FreddyReaction.LockedExitReaction: return "Locked!";
                case FreddyReaction.ExitUnlockedReaction: return "Unlocked!";
                case FreddyReaction.WinCelebration: return "WIN!";
                case FreddyReaction.LossReaction: return "Lost...";
                default: throw new ArgumentOutOfRangeException(nameof(reaction), reaction, "Unknown reaction.");
            }
        }

        private static Color ColorFor(FreddyReaction reaction)
        {
            switch (reaction)
            {
                case FreddyReaction.Idle: return Color.white;
                case FreddyReaction.FlipAnticipation: return new Color(1f, 0.9f, 0.4f);
                case FreddyReaction.EmptyReaction: return new Color(0.7f, 0.7f, 0.8f);
                case FreddyReaction.ExtraFlipReaction: return new Color(0.5f, 0.9f, 1f);
                case FreddyReaction.KeyReaction: return new Color(1f, 0.85f, 0.1f);
                case FreddyReaction.LockedExitReaction: return new Color(0.9f, 0.4f, 0.2f);
                case FreddyReaction.ExitUnlockedReaction: return new Color(0.4f, 1f, 0.5f);
                case FreddyReaction.WinCelebration: return new Color(0.3f, 1f, 0.3f);
                case FreddyReaction.LossReaction: return new Color(0.45f, 0.45f, 0.45f);
                default: throw new ArgumentOutOfRangeException(nameof(reaction), reaction, "Unknown reaction.");
            }
        }

        private static Vector3 ScaleFor(FreddyReaction reaction)
        {
            switch (reaction)
            {
                case FreddyReaction.FlipAnticipation: return new Vector3(0.9f, 1.1f, 1f);
                case FreddyReaction.EmptyReaction: return new Vector3(1f, 0.85f, 1f);
                case FreddyReaction.ExtraFlipReaction: return new Vector3(1.15f, 1.15f, 1f);
                case FreddyReaction.KeyReaction: return new Vector3(1.1f, 1.1f, 1f);
                case FreddyReaction.LockedExitReaction: return new Vector3(0.95f, 0.95f, 1f);
                case FreddyReaction.ExitUnlockedReaction: return new Vector3(1.1f, 1.1f, 1f);
                case FreddyReaction.WinCelebration: return new Vector3(1.25f, 1.25f, 1f);
                case FreddyReaction.LossReaction: return new Vector3(0.8f, 0.8f, 1f);
                default: return Vector3.one;
            }
        }
    }
}
