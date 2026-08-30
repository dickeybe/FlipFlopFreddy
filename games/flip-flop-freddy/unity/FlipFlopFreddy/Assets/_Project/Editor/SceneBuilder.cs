using FlipFlopFreddy.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FlipFlopFreddy.EditorTools
{
    /// <summary>
    /// Deterministic Unity Editor tool to build the playable FlipFlopFreddy scene.
    /// Creates all required GameObjects, components, and wiring programmatically.
    /// </summary>
    public static class SceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/FlipFlopFreddy.unity";
        private const string LevelJsonPath = "Assets/_Project/Presentation/Levels/first-flip-001.json";
        private const string PanelPrefabPath = "Assets/_Project/Presentation/PanelView.prefab";

        [MenuItem("FlipFlopFreddy/Build Playable Scene")]
        public static void BuildScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Camera
            var cameraGo = new GameObject("Main Camera");
            var camera = cameraGo.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.2f, 0.2f, 0.2f);
            cameraGo.tag = "MainCamera";
            cameraGo.AddComponent<AudioListener>();

            // EventSystem for UI input
            var eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();

            // Canvas
            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();

            // Panel container (grid layout)
            var containerGo = new GameObject("PanelContainer");
            containerGo.transform.SetParent(canvasGo.transform, false);
            var containerRect = containerGo.AddComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0.5f, 0.5f);
            containerRect.anchorMax = new Vector2(0.5f, 0.5f);
            containerRect.anchoredPosition = Vector2.zero;
            containerRect.sizeDelta = new Vector2(500f, 500f);
            var gridLayout = containerGo.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(100f, 100f);
            gridLayout.spacing = new Vector2(10f, 10f);
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 4;

            // HUD
            var hudGo = new GameObject("HUD");
            hudGo.transform.SetParent(canvasGo.transform, false);
            var hudRect = hudGo.AddComponent<RectTransform>();
            hudRect.anchorMin = new Vector2(0f, 1f);
            hudRect.anchorMax = new Vector2(1f, 1f);
            hudRect.pivot = new Vector2(0.5f, 1f);
            hudRect.anchoredPosition = Vector2.zero;
            hudRect.sizeDelta = new Vector2(0f, 100f);

            var titleGo = CreateTextElement("GameTitleText", "Flip-Flop Freddy", hudGo.transform, new Vector2(0f, -20f));
            titleGo.GetComponent<Text>().fontSize = 22;
            var objectiveGo = CreateTextElement("ObjectiveText", "Find the Key, then reveal the Exit.", hudGo.transform, new Vector2(0f, -48f));
            var controlsGo = CreateTextElement("ControlsText", "Click a panel to flip it. Find the Key, then the Exit.", hudGo.transform, new Vector2(0f, -72f));
            controlsGo.GetComponent<Text>().fontSize = 14;
            var flipCounterGo = CreateTextElement("FlipCounterText", "Flips: 4", hudGo.transform, new Vector2(0f, -92f));
            flipCounterGo.GetComponent<Text>().fontSize = 14;
            hudRect.sizeDelta = new Vector2(0f, 116f);

            // Terminal overlay
            var terminalGo = new GameObject("TerminalOverlay");
            terminalGo.transform.SetParent(canvasGo.transform, false);
            var terminalRect = terminalGo.AddComponent<RectTransform>();
            terminalRect.anchorMin = Vector2.zero;
            terminalRect.anchorMax = Vector2.one;
            terminalRect.sizeDelta = Vector2.zero;
            var terminalImage = terminalGo.AddComponent<Image>();
            terminalImage.color = new Color(0f, 0f, 0f, 0.8f);
            terminalGo.SetActive(false);

            var terminalTextGo = CreateTextElement("TerminalText", "You Win!", terminalGo.transform, new Vector2(0f, 50f));
            var restartButtonGo = CreateButton("RestartButton", "Restart", terminalGo.transform, new Vector2(0f, -50f));
            var quitButtonGo = CreateButton("QuitButton", "Quit", terminalGo.transform, new Vector2(0f, -130f));
            var quitControlGo = new GameObject("QuitControl");
            var quitControl = quitControlGo.AddComponent<QuitControl>();
            quitButtonGo.GetComponent<Button>().onClick.AddListener(quitControl.Quit);

            // Freddy placeholder UI (UGUI primitives only — no external assets)
            var freddyBodyGo = new GameObject("FreddyBody");
            freddyBodyGo.transform.SetParent(canvasGo.transform, false);
            var freddyRect = freddyBodyGo.AddComponent<RectTransform>();
            freddyRect.anchorMin = new Vector2(1f, 0f);
            freddyRect.anchorMax = new Vector2(1f, 0f);
            freddyRect.pivot = new Vector2(1f, 0f);
            freddyRect.anchoredPosition = new Vector2(-20f, 20f);
            freddyRect.sizeDelta = new Vector2(80f, 80f);
            var freddyImage = freddyBodyGo.AddComponent<Image>();
            freddyImage.color = Color.white;

            var freddyLabelGo = CreateTextElement("FreddyLabel", "Idle", freddyBodyGo.transform, new Vector2(0f, -60f));
            var freddyPropLabel = freddyLabelGo.GetComponent<Text>();
            freddyPropLabel.fontSize = 14;

            var keyPropGo = new GameObject("KeyProp");
            keyPropGo.transform.SetParent(freddyBodyGo.transform, false);
            var keyPropRect = keyPropGo.AddComponent<RectTransform>();
            keyPropRect.anchoredPosition = new Vector2(50f, 40f);
            keyPropRect.sizeDelta = new Vector2(24f, 24f);
            var keyPropImage = keyPropGo.AddComponent<Image>();
            keyPropImage.color = new Color(1f, 0.85f, 0.1f);
            keyPropGo.SetActive(false);

            var freddyViewGo = new GameObject("FreddyView");
            var freddyView = freddyViewGo.AddComponent<FreddyView>();
            freddyView.Configure(freddyImage, freddyPropLabel, keyPropGo);

            var reactionPlayerGo = new GameObject("ReactionSequencePlayer");
            var reactionPlayer = reactionPlayerGo.AddComponent<ReactionSequencePlayer>();
            reactionPlayer.Configure(freddyView, ReactionSettings.Default);

            // Create panel prefab asset
            var panelPrefabGo = CreatePanelPrefabTemplate();
            var panelPrefab = PrefabUtility.SaveAsPrefabAsset(panelPrefabGo, PanelPrefabPath);
            Object.DestroyImmediate(panelPrefabGo);

            // BoardView
            var boardGo = new GameObject("BoardView");
            var boardView = boardGo.AddComponent<BoardView>();

            // HudView
            var hudViewGo = new GameObject("HudView");
            var hudView = hudViewGo.AddComponent<HudView>();
            hudView.Configure(
                objectiveGo.GetComponent<Text>(),
                flipCounterGo.GetComponent<Text>(),
                terminalGo,
                terminalTextGo.GetComponent<Text>(),
                restartButtonGo.GetComponent<Button>());

            // PuzzlePresenter
            var presenterGo = new GameObject("PuzzlePresenter");
            var presenter = presenterGo.AddComponent<PuzzlePresenter>();

            // GameBootstrapper
            var bootstrapperGo = new GameObject("GameBootstrapper");
            var bootstrapper = bootstrapperGo.AddComponent<GameBootstrapper>();

            // Wire references via SerializedObject
            WireReferences(bootstrapper, boardView, hudView, presenter, panelPrefab.GetComponent<PanelView>(), containerGo.transform, freddyView, reactionPlayer);

            // Integrate the corrected Freddy character into the already-open generated scene so
            // every rebuilt playable scene includes Freddy3D. Reuses the shared asset pipeline and
            // in-scene wiring; no scene reopen/rebuild recursion.
            var freddyPrefab = FreddyCharacterIntegration.EnsureAssets();
            FreddyCharacterIntegration.IntegrateIntoOpenScene(freddyPrefab, scene);

            // Save scene
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"Scene built and saved to {ScenePath}");
        }

        private static GameObject CreateTextElement(string name, string text, Transform parent, Vector2 position)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(400f, 30f);
            var textComponent = go.AddComponent<Text>();
            textComponent.text = text;
            textComponent.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            textComponent.fontSize = 18;
            textComponent.alignment = TextAnchor.MiddleCenter;
            textComponent.color = Color.white;
            return go;
        }

        private static GameObject CreateButton(string name, string label, Transform parent, Vector2 position)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(200f, 50f);
            var image = go.AddComponent<Image>();
            image.color = Color.gray;
            var button = go.AddComponent<Button>();

            var textGo = CreateTextElement("Text", label, go.transform, Vector2.zero);
            textGo.GetComponent<Text>().color = Color.black;

            return go;
        }

        private static GameObject CreatePanelPrefabTemplate()
        {
            var go = new GameObject("PanelView");
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(100f, 100f);
            var image = go.AddComponent<Image>();
            image.color = Color.gray;
            var button = go.AddComponent<Button>();
            var panelView = go.AddComponent<PanelView>();

            var textGo = CreateTextElement("ContentLabel", "?", go.transform, Vector2.zero);
            var text = textGo.GetComponent<Text>();
            text.color = Color.black;

            panelView.Configure(image, text, button);
            return go;
        }

        private static void WireReferences(GameBootstrapper bootstrapper, BoardView boardView, HudView hudView, PuzzlePresenter presenter, PanelView panelPrefab, Transform panelContainer, FreddyView freddyView, ReactionSequencePlayer reactionPlayer)
        {
            var levelJson = AssetDatabase.LoadAssetAtPath<TextAsset>(LevelJsonPath);

            var bootstrapperSo = new SerializedObject(bootstrapper);
            bootstrapperSo.FindProperty("levelJson").objectReferenceValue = levelJson;
            bootstrapperSo.FindProperty("panelPrefab").objectReferenceValue = panelPrefab;
            bootstrapperSo.FindProperty("panelContainer").objectReferenceValue = panelContainer;
            bootstrapperSo.FindProperty("boardView").objectReferenceValue = boardView;
            bootstrapperSo.FindProperty("hudView").objectReferenceValue = hudView;
            bootstrapperSo.FindProperty("puzzlePresenter").objectReferenceValue = presenter;
            bootstrapperSo.FindProperty("freddyView").objectReferenceValue = freddyView;
            bootstrapperSo.FindProperty("reactionPlayer").objectReferenceValue = reactionPlayer;
            bootstrapperSo.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
