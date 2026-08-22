using System;
using FlipFlopFreddy.Domain;
using UnityEngine;
using UnityEngine.UI;

namespace FlipFlopFreddy.Unity
{
    /// <summary>
    /// View for a single board panel. Handles visual state and click/tap detection.
    /// References are serialized for persistence; Configure API available for tests/builder.
    /// </summary>
    public sealed class PanelView : MonoBehaviour
    {
        [SerializeField] private Image panelImage;
        [SerializeField] private Text contentLabel;
        [SerializeField] private Button button;

        private PanelCoordinate coordinate;
        private PanelContent content;
        private bool isRevealed;

        public PanelCoordinate Coordinate => coordinate;
        public bool IsRevealed => isRevealed;
        public RectTransform RectTransform => transform as RectTransform;
        public bool IsConfigured => panelImage != null && contentLabel != null && button != null;

        /// <summary>
        /// Explicit configuration API for tests/builder. Serialized references persist in scene/prefab.
        /// </summary>
        public void Configure(Image image, Text label, Button btn)
        {
            panelImage = image ?? throw new ArgumentNullException(nameof(image));
            contentLabel = label ?? throw new ArgumentNullException(nameof(label));
            button = btn ?? throw new ArgumentNullException(nameof(btn));
        }

        public void Initialize(PanelCoordinate coord, PanelContent panelContent)
        {
            if (!IsConfigured)
                throw new InvalidOperationException("PanelView must have Image, Text, and Button references before Initialize.");

            coordinate = coord;
            content = panelContent;
            isRevealed = false;
            UpdateVisuals();
        }

        public void SetRevealed(bool revealed)
        {
            isRevealed = revealed;
            UpdateVisuals();
        }

        public void SetInteractable(bool interactable)
        {
            if (button != null) button.interactable = interactable;
        }

        private void UpdateVisuals()
        {
            if (contentLabel != null)
                contentLabel.text = isRevealed ? content.ToString() : "?";
            if (panelImage != null)
                panelImage.color = isRevealed ? Color.white : Color.gray;
        }
    }
}
