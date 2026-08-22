using System;
using UnityEngine;

namespace FlipFlopFreddy.Unity
{
    /// <summary>
    /// Single pointer abstraction for mouse and touch input.
    /// Implementations live in FlipFlopFreddy.Unity and use the Input System package.
    /// </summary>
    public interface IPointerInput
    {
        event Action<Vector2> PointerPressed;
        bool IsEnabled { get; set; }
    }
}
