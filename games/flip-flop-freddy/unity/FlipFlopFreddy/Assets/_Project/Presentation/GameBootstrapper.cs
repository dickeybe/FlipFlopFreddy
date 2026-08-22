using FlipFlopFreddy.Application;
using UnityEngine;

namespace FlipFlopFreddy.Unity
{
    /// <summary>
    /// Composition root: constructs adapters and starts the puzzle session.
    /// </summary>
    public sealed class GameBootstrapper : MonoBehaviour
    {
        [SerializeField] private TextAsset levelJson;
        [SerializeField] private PanelView panelPrefab;
        [SerializeField] private Transform panelContainer;
        [SerializeField] private BoardView boardView;
        [SerializeField] private HudView hudView;
        [SerializeField] private PuzzlePresenter puzzlePresenter;
        [SerializeField] private FreddyView freddyView;
        [SerializeField] private ReactionSequencePlayer reactionPlayer;

        private UnityPointerInput pointerInput;

        private void Awake()
        {
            pointerInput = new UnityPointerInput();
            var levelLoader = new TextAssetLevelSource(levelJson);

            boardView.Initialize(panelPrefab, panelContainer);
            puzzlePresenter.Configure(boardView, hudView, levelLoader, pointerInput, reactionPlayer, freddyView);
        }

        private void Start()
        {
            puzzlePresenter.StartPuzzle();
        }

        private void OnDestroy()
        {
            pointerInput?.Dispose();
        }
    }
}
