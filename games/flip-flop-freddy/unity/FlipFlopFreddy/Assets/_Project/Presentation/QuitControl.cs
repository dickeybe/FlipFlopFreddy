using UnityEngine;

namespace FlipFlopFreddy.Unity
{
    /// <summary>
    /// Standalone quit control for the Windows build. Safe no-op in the Editor and on platforms
    /// where Application.Quit is unsupported (e.g., WebGL), so it never breaks Editor or WebGL.
    /// Presentation-boundary only; no domain interaction.
    /// </summary>
    public sealed class QuitControl : MonoBehaviour
    {
        public void Quit()
        {
#if UNITY_EDITOR
            // Editor: nothing to quit; safe no-op.
#elif UNITY_WEBGL
            // WebGL: Application.Quit is unsupported; intentionally a no-op per platform boundary.
#else
            Application.Quit();
#endif
        }
    }
}
