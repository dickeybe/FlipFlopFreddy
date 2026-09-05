using UnityEngine;
using UnityEngine.InputSystem;

namespace FlipFlopFreddy.Unity
{
    /// <summary>Presentation-only camera. Never reads hidden route information.</summary>
    public sealed class JourneyCameraRig : MonoBehaviour
    {
        private Camera view;
        private Transform character;
        private Renderer[] characterRenderers = new Renderer[0];
        private bool[] rendererStates = new bool[0];
        private float span;
        private bool dragging;
        public float Yaw { get; private set; } = 25;
        public float Zoom { get; private set; } = 1;
        public bool FreddyView { get; private set; }
        private void Update()
        {
            var mouse = Mouse.current;
            var keyboard = Keyboard.current;
            HandleInput(mouse != null ? mouse.position.ReadValue() : new Vector2(-1, -1),
                mouse != null ? mouse.delta.ReadValue() : Vector2.zero,
                mouse != null && mouse.rightButton.wasPressedThisFrame,
                mouse != null && mouse.rightButton.isPressed,
                mouse != null ? mouse.scroll.ReadValue().y : 0,
                keyboard != null && keyboard.rKey.wasPressedThisFrame,
                keyboard != null && keyboard.vKey.wasPressedThisFrame, UnityEngine.Application.isFocused);
        }
        public void HandleInput(Vector2 position, Vector2 delta, bool rightPressed, bool rightHeld,
            float scroll, bool reset, bool toggle, bool focused)
        {
            if (!focused || view == null) { dragging = false; return; }
            var overBoard = view.pixelRect.Contains(position);
            if (reset) { dragging = false; ResetView(); return; }
            if (toggle) ToggleFreddyView();
            if (!rightHeld || !overBoard) dragging = false;
            else if (rightPressed) dragging = true;
            if (dragging) Rotate(delta.x * .18f);
            if (overBoard && scroll != 0) ChangeZoom(-Mathf.Sign(scroll) * .1f);
        }
        public void Configure(Camera camera, Transform freddy, float boardSpan)
        {
            RestoreCharacter();
            view = camera; character = freddy; span = boardSpan;
            characterRenderers = character.GetComponentsInChildren<Renderer>();
            rendererStates = new bool[characterRenderers.Length];
            for (var i = 0; i < rendererStates.Length; i++) rendererStates[i] = characterRenderers[i].enabled;
            ResetView();
        }
        public void Rotate(float degrees) { Yaw = Mathf.Clamp(Yaw + degrees, -60, 60); Apply(); }
        public void ChangeZoom(float amount) { Zoom = Mathf.Clamp(Zoom + amount, .8f, 1.4f); Apply(); }
        public void ResetView() { dragging = false; RestoreCharacter(); FreddyView = false; Yaw = 25; Zoom = 1; Apply(); }
        public void ToggleFreddyView()
        {
            FreddyView = !FreddyView;
            for (var i = 0; i < characterRenderers.Length; i++)
                if (characterRenderers[i] != null) characterRenderers[i].enabled = !FreddyView && rendererStates[i];
            Apply();
        }
        private void RestoreCharacter()
        {
            for (var i = 0; i < characterRenderers.Length; i++)
                if (characterRenderers[i] != null) characterRenderers[i].enabled = rendererStates[i];
        }
        private void LateUpdate() { Apply(); }
        private void Apply()
        {
            if (view == null || character == null) return;
            view.orthographic = false;
            view.nearClipPlane = .08f; view.farClipPlane = 100;
            if (FreddyView)
            {
                // Always look down the public left-to-right route direction, never
                // at the hidden safe stone. No locomotion or extra puzzle information.
                view.fieldOfView = Mathf.Clamp(65 * Zoom, 50, 85);
                view.transform.position = character.position + Vector3.up * 1.35f;
                view.transform.rotation = Quaternion.Euler(22, 90 + Yaw - 25, 0);
                return;
            }
            view.fieldOfView = 42;
            var target = new Vector3(0, .5f, 0);
            var rotation = Quaternion.Euler(38, Yaw, 0);
            var inverse = Quaternion.Inverse(rotation);
            var tan = Mathf.Tan(view.fieldOfView * Mathf.Deg2Rad * .5f);
            var aspect = Mathf.Max(.2f, view.aspect);
            var distance = 8f;
            // Fit all board corners after rotation, including character height.
            foreach (var x in new[] { -span * .5f, span * .5f })
            foreach (var y in new[] { -.5f, 2.1f })
            foreach (var z in new[] { -2.8f, 2.8f })
            {
                var corner = inverse * (new Vector3(x, y, z) - target);
                distance = Mathf.Max(distance, Mathf.Abs(corner.x) / (tan * aspect) - corner.z,
                    Mathf.Abs(corner.y) / tan - corner.z);
            }
            view.transform.SetPositionAndRotation(target - rotation * Vector3.forward * (distance * Zoom), rotation);
        }
        private void OnDestroy() { RestoreCharacter(); }
    }
}
