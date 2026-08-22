using System;
using System.Collections.Generic;
using FlipFlopFreddy.Domain;
using UnityEngine;

namespace FlipFlopFreddy.Unity
{
    /// <summary>
    /// Creates and binds 16 PanelView instances to board coordinates.
    /// Requires explicit initialization with a valid panel prefab before BuildBoard.
    /// </summary>
    public sealed class BoardView : MonoBehaviour
    {
        private PanelView panelPrefab;
        private Transform panelContainer;
        private float panelSpacing = 110f;

        private readonly Dictionary<PanelCoordinate, PanelView> panels = new Dictionary<PanelCoordinate, PanelView>();

        public IReadOnlyDictionary<PanelCoordinate, PanelView> Panels => panels;
        public int PanelCount => panels.Count;
        public bool IsInitialized { get; private set; }

        /// <summary>
        /// Explicit initialization API. Must be called before BuildBoard.
        /// </summary>
        public void Initialize(PanelView prefab, Transform container, float spacing = 110f)
        {
            panelPrefab = prefab ?? throw new ArgumentNullException(nameof(prefab));
            panelContainer = container != null ? container : transform;
            panelSpacing = spacing;
            IsInitialized = true;
        }

        public void BuildBoard(LevelDefinition level)
        {
            if (!IsInitialized)
                throw new InvalidOperationException("BoardView must be initialized with a panel prefab before BuildBoard.");

            ClearBoard();
            var size = level.BoardSize;
            for (var y = 0; y < size.Height; y++)
            for (var x = 0; x < size.Width; x++)
            {
                var coordinate = new PanelCoordinate(x, y);
                var panel = Instantiate(panelPrefab, panelContainer);
                panel.Initialize(coordinate, level.ContentAt(coordinate));
                panel.transform.localPosition = new Vector3(x * panelSpacing, -y * panelSpacing, 0f);
                panels[coordinate] = panel;
            }
        }

        public void SetAllRevealed(bool revealed)
        {
            foreach (var panel in panels.Values)
                panel.SetRevealed(revealed);
        }

        public void SetPanelRevealed(PanelCoordinate coordinate, bool revealed)
        {
            if (panels.TryGetValue(coordinate, out var panel))
                panel.SetRevealed(revealed);
        }

        public void SetAllInteractable(bool interactable)
        {
            foreach (var panel in panels.Values)
                panel.SetInteractable(interactable);
        }

        public PanelView GetPanelAt(Vector2 screenPosition, Camera camera)
        {
            foreach (var kvp in panels)
            {
                var panel = kvp.Value;
                var rectTransform = panel.RectTransform;
                if (rectTransform == null) continue;

                // Determine proper event camera from parent Canvas
                var canvas = rectTransform.GetComponentInParent<Canvas>();
                Camera eventCamera = null;
                if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                    eventCamera = canvas.worldCamera;

                if (RectTransformUtility.RectangleContainsScreenPoint(rectTransform, screenPosition, eventCamera))
                    return panel;
            }
            return null;
        }

        public void ResetVisualState(LevelDefinition level)
        {
            foreach (var kvp in panels)
            {
                kvp.Value.SetRevealed(false);
                kvp.Value.SetInteractable(false);
            }
        }

        private void ClearBoard()
        {
            foreach (var panel in panels.Values)
                if (panel != null) Destroy(panel.gameObject);
            panels.Clear();
        }
    }
}
