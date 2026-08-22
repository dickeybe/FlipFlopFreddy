using System;
using UnityEngine;
using UnityEngine.UI;

namespace FlipFlopFreddy.Unity
{
    /// <summary>
    /// HUD showing objective text, flip counter, and terminal overlay with Restart.
    /// References are serialized for persistence; Configure API available for tests/builder.
    /// </summary>
    public sealed class HudView : MonoBehaviour
    {
        [SerializeField] private Text objectiveText;
        [SerializeField] private Text flipCounterText;
        [SerializeField] private GameObject terminalOverlay;
        [SerializeField] private Text terminalText;
        [SerializeField] private Button restartButton;

        public string ObjectiveText => objectiveText != null ? objectiveText.text : null;
        public string FlipCounterText => flipCounterText != null ? flipCounterText.text : null;
        public bool IsTerminalVisible => terminalOverlay != null && terminalOverlay.activeSelf;
        public string TerminalMessage => terminalText != null ? terminalText.text : null;
        public bool IsConfigured => objectiveText != null && flipCounterText != null && terminalOverlay != null && terminalText != null && restartButton != null;

        /// <summary>
        /// Explicit configuration API for tests/builder. Serialized references persist in scene.
        /// </summary>
        public void Configure(Text objective, Text flipCounter, GameObject terminal, Text terminalMsg, Button restart)
        {
            objectiveText = objective ?? throw new ArgumentNullException(nameof(objective));
            flipCounterText = flipCounter ?? throw new ArgumentNullException(nameof(flipCounter));
            terminalOverlay = terminal ?? throw new ArgumentNullException(nameof(terminal));
            terminalText = terminalMsg ?? throw new ArgumentNullException(nameof(terminalMsg));
            restartButton = restart ?? throw new ArgumentNullException(nameof(restart));

            objectiveText.text = "Find the Key, then reveal the Exit.";
            terminalOverlay.SetActive(false);
        }

        public void SetFlipCount(int flips)
        {
            if (!IsConfigured) throw new InvalidOperationException("HudView must have all references before use.");
            flipCounterText.text = $"Flips: {flips}";
        }

        public void ShowTerminal(bool won)
        {
            if (!IsConfigured) throw new InvalidOperationException("HudView must have all references before use.");
            terminalOverlay.SetActive(true);
            terminalText.text = won ? "You Win!" : "Game Over";
        }

        public void HideTerminal()
        {
            if (!IsConfigured) throw new InvalidOperationException("HudView must have all references before use.");
            terminalOverlay.SetActive(false);
        }

        public void SetRestartCallback(UnityEngine.Events.UnityAction callback)
        {
            if (!IsConfigured) throw new InvalidOperationException("HudView must have all references before use.");
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(callback);
        }

        public void SimulateRestartClick()
        {
            if (!IsConfigured) throw new InvalidOperationException("HudView must have all references before use.");
            restartButton.onClick.Invoke();
        }
    }
}
