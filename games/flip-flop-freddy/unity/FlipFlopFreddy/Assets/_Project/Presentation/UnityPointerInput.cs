using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FlipFlopFreddy.Unity
{
    /// <summary>
    /// Input System implementation of the pointer abstraction.
    /// Handles both mouse and touch through a single press action.
    /// </summary>
    public sealed class UnityPointerInput : IPointerInput, IDisposable
    {
        private readonly InputAction pointerPress;
        private readonly InputAction pointerPosition;

        public event Action<Vector2> PointerPressed;

        public bool IsEnabled { get; set; }

        public UnityPointerInput()
        {
            pointerPress = new InputAction("PointerPress", InputActionType.Button);
            pointerPress.AddBinding("<Mouse>/leftButton");
            pointerPress.AddBinding("<Touchscreen>/primaryTouch/press");

            pointerPosition = new InputAction("PointerPosition", InputActionType.Value);
            pointerPosition.AddBinding("<Mouse>/position");
            pointerPosition.AddBinding("<Touchscreen>/primaryTouch/position");

            pointerPress.performed += OnPointerPress;
            pointerPress.Enable();
            pointerPosition.Enable();
        }

        private void OnPointerPress(InputAction.CallbackContext context)
        {
            if (!IsEnabled) return;
            var position = pointerPosition.ReadValue<Vector2>();
            PointerPressed?.Invoke(position);
        }

        public void Dispose()
        {
            pointerPress.performed -= OnPointerPress;
            pointerPress.Disable();
            pointerPosition.Disable();
            pointerPress.Dispose();
            pointerPosition.Dispose();
        }
    }
}
