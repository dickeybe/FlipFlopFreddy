using System.Collections;
using FlipFlopFreddy.Application;
using FlipFlopFreddy.Domain;
using FlipFlopFreddy.Unity;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FlipFlopFreddy.Unity.Tests
{
    public sealed class BoardIntegrationTests
    {
        private GameObject testRoot;
        private GameObject canvasGo;
        private GameObject cameraGo;
        private GameObject panelPrefab;
        private BoardView boardView;
        private HudView hudView;
        private PuzzlePresenter presenter;
        private FreddyView freddyView;
        private ReactionSequencePlayer reactionPlayer;
        private TestPointerInput pointerInput;
        private Camera testCamera;

        [SetUp]
        public void SetUp()
        {
            testRoot = new GameObject("TestRoot");

            // Create camera
            cameraGo = new GameObject("TestCamera");
            testCamera = cameraGo.AddComponent<Camera>();
            testCamera.orthographic = true;
            testCamera.orthographicSize = 5f;
            cameraGo.transform.SetParent(testRoot.transform);

            // Create canvas
            canvasGo = new GameObject("TestCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = testCamera;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();
            canvasGo.transform.SetParent(testRoot.transform);

            // Create panel container
            var containerGo = new GameObject("PanelContainer");
            containerGo.transform.SetParent(canvasGo.transform, false);
            var containerRect = containerGo.AddComponent<RectTransform>();
            containerRect.sizeDelta = new Vector2(500f, 500f);
            var gridLayout = containerGo.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(100f, 100f);
            gridLayout.spacing = new Vector2(10f, 10f);
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 4;

            // Create panel prefab
            panelPrefab = CreatePanelPrefab();

            // Create views
            boardView = testRoot.AddComponent<BoardView>();
            hudView = CreateHudView();
            presenter = testRoot.AddComponent<PuzzlePresenter>();
            pointerInput = new TestPointerInput();

            freddyView = CreateFreddyView();
            reactionPlayer = testRoot.AddComponent<ReactionSequencePlayer>();

            boardView.Initialize(panelPrefab.GetComponent<PanelView>(), containerGo.transform);
        }

        [TearDown]
        public void TearDown()
        {
            if (testRoot != null) Object.Destroy(testRoot);
            if (panelPrefab != null) Object.Destroy(panelPrefab);
        }

        private static GameObject CreatePanelPrefab()
        {
            var prefab = new GameObject("PanelPrefab");
            var rect = prefab.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(100f, 100f);
            var image = prefab.AddComponent<Image>();
            image.color = Color.gray;
            var button = prefab.AddComponent<Button>();
            var panelView = prefab.AddComponent<PanelView>();

            var textGo = new GameObject("ContentLabel");
            textGo.transform.SetParent(prefab.transform, false);
            var textRect = textGo.AddComponent<RectTransform>();
            textRect.sizeDelta = new Vector2(100f, 100f);
            var text = textGo.AddComponent<Text>();
            text.text = "?";
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.black;

            panelView.Configure(image, text, button);
            return prefab;
        }

        private HudView CreateHudView()
        {
            var hudGo = new GameObject("HudView");
            hudGo.transform.SetParent(canvasGo.transform, false);
            var hud = hudGo.AddComponent<HudView>();

            var objectiveGo = CreateTextElement("ObjectiveText", "Find the Key, then reveal the Exit.", hudGo.transform);
            var flipCounterGo = CreateTextElement("FlipCounterText", "Flips: 4", hudGo.transform);
            var terminalGo = new GameObject("TerminalOverlay");
            terminalGo.transform.SetParent(hudGo.transform, false);
            terminalGo.SetActive(false);
            var terminalTextGo = CreateTextElement("TerminalText", "You Win!", terminalGo.transform);
            var restartButtonGo = CreateButton("RestartButton", "Restart", terminalGo.transform);

            hud.Configure(
                objectiveGo.GetComponent<Text>(),
                flipCounterGo.GetComponent<Text>(),
                terminalGo,
                terminalTextGo.GetComponent<Text>(),
                restartButtonGo.GetComponent<Button>());

            return hud;
        }

        private FreddyView CreateFreddyView()
        {
            var bodyGo = new GameObject("FreddyBody");
            bodyGo.transform.SetParent(canvasGo.transform, false);
            bodyGo.AddComponent<RectTransform>();
            var bodyImage = bodyGo.AddComponent<Image>();

            var labelGo = CreateTextElement("FreddyLabel", "Idle", bodyGo.transform);
            var label = labelGo.GetComponent<Text>();

            var keyPropGo = new GameObject("KeyProp");
            keyPropGo.transform.SetParent(bodyGo.transform, false);
            keyPropGo.AddComponent<RectTransform>();
            keyPropGo.SetActive(false);

            var view = testRoot.AddComponent<FreddyView>();
            view.Configure(bodyImage, label, keyPropGo);
            return view;
        }

        private static GameObject CreateTextElement(string name, string text, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(400f, 30f);
            var textComponent = go.AddComponent<Text>();
            textComponent.text = text;
            textComponent.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            textComponent.fontSize = 18;
            textComponent.alignment = TextAnchor.MiddleCenter;
            textComponent.color = Color.white;
            return go;
        }

        private static GameObject CreateButton(string name, string label, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200f, 50f);
            var image = go.AddComponent<Image>();
            image.color = Color.gray;
            var button = go.AddComponent<Button>();
            var textGo = CreateTextElement("Text", label, go.transform);
            textGo.GetComponent<Text>().color = Color.black;
            return go;
        }

        [UnityTest]
        public IEnumerator BoardView_BindsExactly16Panels()
        {
            var level = CreateTestLevel();
            boardView.BuildBoard(level);
            yield return null;

            Assert.That(boardView.PanelCount, Is.EqualTo(16));
        }

        [UnityTest]
        public IEnumerator Preview_RevealsThenConcealsAllPanels()
        {
            var level = CreateTestLevel();
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f);
            presenter.StartPuzzle();

            yield return null;
            foreach (var panel in boardView.Panels.Values)
                Assert.That(panel.IsRevealed, Is.True);

            yield return new WaitForSeconds(0.2f);

            foreach (var panel in boardView.Panels.Values)
                Assert.That(panel.IsRevealed, Is.False);
        }

        [UnityTest]
        public IEnumerator Input_BlockedDuringPreview_NoStateChange()
        {
            var level = CreateTestLevel();
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f);
            presenter.StartPuzzle();

            yield return null;
            var initialFlips = presenter.CurrentState.RemainingFlips;

            // Presenter should have disabled input during preview
            Assert.That(presenter.IsInputEnabled, Is.False);

            pointerInput.SimulatePress(Vector2.zero);

            yield return null;

            Assert.That(presenter.CurrentState.RemainingFlips, Is.EqualTo(initialFlips));
        }

        [UnityTest]
        public IEnumerator SingleActivation_IssuesExactlyOneFlip()
        {
            var level = CreateTestLevel();
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f, reactionDelay: 0.05f);
            presenter.StartPuzzle();

            yield return new WaitForSeconds(0.2f);

            var initialFlips = presenter.CurrentState.RemainingFlips;
            var targetPanel = GetPanelAtCoordinate(new PanelCoordinate(3, 3));
            var screenPos = RectTransformUtility.WorldToScreenPoint(testCamera, targetPanel.transform.position);
            pointerInput.SimulatePress(screenPos);

            yield return new WaitForSeconds(0.5f);

            Assert.That(presenter.CurrentState.RemainingFlips, Is.EqualTo(initialFlips - 1));
        }

        [UnityTest]
        public IEnumerator DoubleActivation_BlockedByGating()
        {
            var level = CreateTestLevel();
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f, reactionDelay: 0.05f);
            presenter.StartPuzzle();

            yield return new WaitForSeconds(0.2f);

            var initialFlips = presenter.CurrentState.RemainingFlips;
            var targetPanel = GetPanelAtCoordinate(new PanelCoordinate(3, 3));
            var screenPos = RectTransformUtility.WorldToScreenPoint(testCamera, targetPanel.transform.position);
            pointerInput.SimulatePress(screenPos);
            pointerInput.SimulatePress(screenPos);

            yield return new WaitForSeconds(0.5f);

            Assert.That(presenter.CurrentState.RemainingFlips, Is.EqualTo(initialFlips - 1));
        }

        [UnityTest]
        public IEnumerator TerminalState_BlocksInput()
        {
            var level = CreateTestLevel(initialFlips: 1);
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f, reactionDelay: 0.05f);
            presenter.StartPuzzle();

            yield return new WaitForSeconds(0.2f);
            var targetPanel = GetPanelAtCoordinate(new PanelCoordinate(3, 3));
            var screenPos = RectTransformUtility.WorldToScreenPoint(testCamera, targetPanel.transform.position);
            pointerInput.SimulatePress(screenPos);
            yield return new WaitForSeconds(0.5f);

            Assert.That(presenter.IsInputEnabled, Is.False);
        }

        [UnityTest]
        public IEnumerator Restart_ClearsStaleRevealedPanels()
        {
            var level = CreateTestLevel();
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f, reactionDelay: 0.05f);
            presenter.StartPuzzle();

            yield return new WaitForSeconds(0.2f);
            var targetPanel = GetPanelAtCoordinate(new PanelCoordinate(3, 3));
            var screenPos = RectTransformUtility.WorldToScreenPoint(testCamera, targetPanel.transform.position);
            pointerInput.SimulatePress(screenPos);
            yield return new WaitForSeconds(0.5f);

            presenter.RestartPuzzle();
            yield return null;

            // After restart, preview begins with all panels revealed
            foreach (var panel in boardView.Panels.Values)
                Assert.That(panel.IsRevealed, Is.True);

            yield return new WaitForSeconds(0.2f);

            // After preview completes, all panels concealed
            foreach (var panel in boardView.Panels.Values)
                Assert.That(panel.IsRevealed, Is.False);
        }

        [UnityTest]
        public IEnumerator OrderedPresentation_InputCompletionGate()
        {
            var level = CreateTestLevel();
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f, reactionDelay: 0.1f);
            presenter.StartPuzzle();

            yield return new WaitForSeconds(0.2f);

            var targetPanel = GetPanelAtCoordinate(new PanelCoordinate(3, 3));
            var screenPos = RectTransformUtility.WorldToScreenPoint(testCamera, targetPanel.transform.position);
            pointerInput.SimulatePress(screenPos);

            // During presentation, input should be disabled
            yield return null;
            Assert.That(presenter.IsInputEnabled, Is.False);
            Assert.That(presenter.IsPresenting, Is.True);

            // After presentation completes, input re-enabled
            yield return new WaitForSeconds(0.5f);
            Assert.That(presenter.IsInputEnabled, Is.True);
            Assert.That(presenter.IsPresenting, Is.False);
        }

        [UnityTest]
        public IEnumerator HudView_UpdatesObjectiveAndFlipCount()
        {
            var level = CreateTestLevel();
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f, reactionDelay: 0.05f);
            presenter.StartPuzzle();

            yield return null;

            // Assert objective text
            Assert.That(hudView.ObjectiveText, Is.EqualTo("Find the Key, then reveal the Exit."));

            // Assert initial flip count
            Assert.That(hudView.FlipCounterText, Is.EqualTo("Flips: 4"));

            yield return new WaitForSeconds(0.2f);

            var targetPanel = GetPanelAtCoordinate(new PanelCoordinate(3, 3));
            var screenPos = RectTransformUtility.WorldToScreenPoint(testCamera, targetPanel.transform.position);
            pointerInput.SimulatePress(screenPos);

            yield return new WaitForSeconds(0.5f);

            // Assert updated flip count
            Assert.That(hudView.FlipCounterText, Is.EqualTo("Flips: 3"));
        }

        [UnityTest]
        public IEnumerator TerminalOverlay_ShowsOnLoss()
        {
            var level = CreateTestLevel(initialFlips: 1);
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f, reactionDelay: 0.05f);
            presenter.StartPuzzle();

            yield return new WaitForSeconds(0.2f);
            var targetPanel = GetPanelAtCoordinate(new PanelCoordinate(3, 3));
            var screenPos = RectTransformUtility.WorldToScreenPoint(testCamera, targetPanel.transform.position);
            pointerInput.SimulatePress(screenPos);
            yield return new WaitForSeconds(0.5f);

            Assert.That(presenter.CurrentState.Status, Is.EqualTo(PuzzleStatus.Lost));
            Assert.That(presenter.IsInputEnabled, Is.False);
            Assert.That(hudView.IsTerminalVisible, Is.True);
            Assert.That(hudView.TerminalMessage, Is.EqualTo("Game Over"));
        }

        [UnityTest]
        public IEnumerator RestartButton_InvokesCleanRestart()
        {
            var level = CreateTestLevel();
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f, reactionDelay: 0.05f);
            presenter.StartPuzzle();

            yield return new WaitForSeconds(0.2f);
            var targetPanel = GetPanelAtCoordinate(new PanelCoordinate(3, 3));
            var screenPos = RectTransformUtility.WorldToScreenPoint(testCamera, targetPanel.transform.position);
            pointerInput.SimulatePress(screenPos);
            yield return new WaitForSeconds(0.5f);

            // Invoke restart via button
            hudView.SimulateRestartClick();
            yield return null;

            // After restart, preview begins with all panels revealed
            foreach (var panel in boardView.Panels.Values)
                Assert.That(panel.IsRevealed, Is.True);

            yield return new WaitForSeconds(0.2f);

            // After preview completes, all panels concealed
            foreach (var panel in boardView.Panels.Values)
                Assert.That(panel.IsRevealed, Is.False);
        }

        [UnityTest]
        public IEnumerator OrderedPresentation_EventsAppliedInSequence()
        {
            var level = CreateTestLevel();
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f, reactionDelay: 0.1f);

            var presentedEvents = new System.Collections.Generic.List<(DomainEvent evt, long sequence)>();
            presenter.EventPresented += (evt, seq) => presentedEvents.Add((evt, seq));

            presenter.StartPuzzle();

            yield return new WaitForSeconds(0.2f);

            var targetPanel = GetPanelAtCoordinate(new PanelCoordinate(3, 3));
            var screenPos = RectTransformUtility.WorldToScreenPoint(testCamera, targetPanel.transform.position);
            pointerInput.SimulatePress(screenPos);

            yield return new WaitForSeconds(0.5f);

            // Verify events were presented in domain sequence order
            Assert.That(presentedEvents.Count, Is.GreaterThan(0));
            for (var i = 1; i < presentedEvents.Count; i++)
                Assert.That(presentedEvents[i].sequence, Is.GreaterThan(presentedEvents[i - 1].sequence));

            // Verify panel was revealed during presentation
            Assert.That(targetPanel.IsRevealed, Is.True);
        }

        [UnityTest]
        public IEnumerator PreviewStarted_PresentedOncePerSession()
        {
            var level = CreateTestLevel();
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f);

            var previewStartedCount = 0;
            presenter.EventPresented += (evt, seq) =>
            {
                if (evt is PreviewStarted) previewStartedCount++;
            };

            presenter.StartPuzzle();
            yield return null;

            Assert.That(previewStartedCount, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator PreviewStarted_PresentedOncePerRestart()
        {
            var level = CreateTestLevel();
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f);

            var previewStartedCount = 0;
            presenter.EventPresented += (evt, seq) =>
            {
                if (evt is PreviewStarted) previewStartedCount++;
            };

            presenter.StartPuzzle();
            yield return null;
            Assert.That(previewStartedCount, Is.EqualTo(1));

            presenter.RestartPuzzle();
            yield return null;
            Assert.That(previewStartedCount, Is.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator PreviewCompleted_FollowsPreviewStarted()
        {
            var level = CreateTestLevel();
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f);

            var eventOrder = new System.Collections.Generic.List<string>();
            presenter.EventPresented += (evt, seq) =>
            {
                if (evt is PreviewStarted) eventOrder.Add("PreviewStarted");
                if (evt is PreviewCompleted) eventOrder.Add("PreviewCompleted");
            };

            presenter.StartPuzzle();
            yield return new WaitForSeconds(0.2f);

            Assert.That(eventOrder.Count, Is.EqualTo(2));
            Assert.That(eventOrder[0], Is.EqualTo("PreviewStarted"));
            Assert.That(eventOrder[1], Is.EqualTo("PreviewCompleted"));
        }

        [UnityTest]
        public IEnumerator Input_EnablesOnlyAfterPreviewCompleted()
        {
            var level = CreateTestLevel();
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f);

            var previewCompletedPresented = false;
            presenter.EventPresented += (evt, seq) =>
            {
                if (evt is PreviewCompleted) previewCompletedPresented = true;
            };

            presenter.StartPuzzle();
            yield return null;

            // Input should be disabled during preview
            Assert.That(presenter.IsInputEnabled, Is.False);
            Assert.That(previewCompletedPresented, Is.False);

            yield return new WaitForSeconds(0.2f);

            // Input should be enabled after PreviewCompleted
            Assert.That(previewCompletedPresented, Is.True);
            Assert.That(presenter.IsInputEnabled, Is.True);
        }

        [UnityTest]
        public IEnumerator FlipEvents_MatchDomainReturnedTypesAndSequences()
        {
            var level = CreateTestLevel();
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f, reactionDelay: 0.05f);

            var presentedEvents = new System.Collections.Generic.List<(System.Type type, long sequence)>();
            presenter.EventPresented += (evt, seq) => presentedEvents.Add((evt.GetType(), seq));

            presenter.StartPuzzle();
            yield return new WaitForSeconds(0.2f);

            var targetPanel = GetPanelAtCoordinate(new PanelCoordinate(3, 3));
            var screenPos = RectTransformUtility.WorldToScreenPoint(testCamera, targetPanel.transform.position);
            pointerInput.SimulatePress(screenPos);

            yield return new WaitForSeconds(0.5f);

            // Verify flip events match expected domain types in order
            var flipEvents = presentedEvents.FindAll(e =>
                e.type == typeof(PanelFlipRequested) ||
                e.type == typeof(FlipSpent) ||
                e.type == typeof(PanelRevealed) ||
                e.type == typeof(ContentEffectApplied));

            Assert.That(flipEvents.Count, Is.EqualTo(4));
            Assert.That(flipEvents[0].type, Is.EqualTo(typeof(PanelFlipRequested)));
            Assert.That(flipEvents[1].type, Is.EqualTo(typeof(FlipSpent)));
            Assert.That(flipEvents[2].type, Is.EqualTo(typeof(PanelRevealed)));
            Assert.That(flipEvents[3].type, Is.EqualTo(typeof(ContentEffectApplied)));

            // Verify sequences are contiguous
            for (var i = 1; i < flipEvents.Count; i++)
                Assert.That(flipEvents[i].sequence, Is.EqualTo(flipEvents[i - 1].sequence + 1));
        }

        // ---- WP-0105 Phase 2: reaction integration tests ----

        [UnityTest]
        public IEnumerator ReactionIntegration_Handoff_ExactlyOncePresentation()
        {
            var level = CreateTestLevel();
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f, reactionDelay: 0.01f);

            var presentedEvents = new System.Collections.Generic.List<DomainEvent>();
            presenter.EventPresented += (evt, seq) => presentedEvents.Add(evt);

            presenter.StartPuzzle();
            yield return new WaitForSeconds(0.2f);

            var targetPanel = GetPanelAtCoordinate(new PanelCoordinate(3, 3));
            var screenPos = RectTransformUtility.WorldToScreenPoint(testCamera, targetPanel.transform.position);
            pointerInput.SimulatePress(screenPos);

            yield return new WaitForSeconds(0.5f);

            // Every flip event presented exactly once through the single authoritative path
            var flipPresented = presentedEvents.FindAll(e =>
                e is PanelFlipRequested || e is FlipSpent || e is PanelRevealed || e is ContentEffectApplied);
            Assert.That(flipPresented.Count, Is.EqualTo(4));
            Assert.That(presentedEvents.FindAll(e => e is PanelRevealed).Count, Is.EqualTo(1),
                "PanelRevealed must be presented exactly once — no double presentation.");
        }

        [UnityTest]
        public IEnumerator ReactionIntegration_CompletionGate_InputReenabledAfterSequence()
        {
            var level = CreateTestLevel();
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f, reactionDelay: 0.1f);
            presenter.StartPuzzle();
            yield return new WaitForSeconds(0.2f);

            var targetPanel = GetPanelAtCoordinate(new PanelCoordinate(3, 3));
            var screenPos = RectTransformUtility.WorldToScreenPoint(testCamera, targetPanel.transform.position);
            pointerInput.SimulatePress(screenPos);

            yield return null;
            Assert.That(presenter.IsInputEnabled, Is.False, "Input must remain disabled during reaction playback.");
            Assert.That(reactionPlayer.IsPlaying, Is.True, "Reaction sequence must be playing.");

            yield return new WaitForSeconds(0.6f);
            Assert.That(reactionPlayer.IsPlaying, Is.False);
            Assert.That(presenter.IsInputEnabled, Is.True, "Input re-enables only after sequence completion.");
        }

        [UnityTest]
        public IEnumerator ReactionIntegration_TerminalOrdering_ReactionBeforeOverlay()
        {
            var level = CreateTestLevel(initialFlips: 1);
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f, reactionDelay: 0.1f);

            // Observe PuzzleLost through the presenter's observation-only hook and record whether
            // the terminal overlay is still hidden at that exact presentation moment. The
            // presenter subscribed to SequenceCompleted first, so we cannot rely on observing
            // overlay state from a later SequenceCompleted subscriber.
            var puzzleLostPresentedCount = 0;
            var overlayHiddenWhenPuzzleLostPresented = false;
            presenter.EventPresented += (evt, seq) =>
            {
                if (evt is PuzzleLost)
                {
                    puzzleLostPresentedCount++;
                    if (!hudView.IsTerminalVisible)
                        overlayHiddenWhenPuzzleLostPresented = true;
                }
            };

            presenter.StartPuzzle();
            yield return new WaitForSeconds(0.2f);

            var targetPanel = GetPanelAtCoordinate(new PanelCoordinate(3, 3));
            var screenPos = RectTransformUtility.WorldToScreenPoint(testCamera, targetPanel.transform.position);
            pointerInput.SimulatePress(screenPos);

            // Bounded wait loop for deterministic completion.
            var deadline = Time.realtimeSinceStartup + 5f;
            while ((puzzleLostPresentedCount == 0 || reactionPlayer.IsPlaying) && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.That(puzzleLostPresentedCount, Is.EqualTo(1),
                "PuzzleLost must be presented exactly once through the single authoritative path.");
            Assert.That(overlayHiddenWhenPuzzleLostPresented, Is.True,
                "Terminal overlay must still be hidden at the moment PuzzleLost is presented; " +
                "the overlay appears only after the complete reaction sequence finishes.");
            Assert.That(hudView.IsTerminalVisible, Is.True,
                "Terminal overlay is visible after the terminal sequence completes.");
            Assert.That(presenter.IsInputEnabled, Is.False, "Input remains disabled throughout.");
            Assert.That(presenter.IsPresenting, Is.False, "Presenter must finish presenting.");
            Assert.That(reactionPlayer.IsPlaying, Is.False, "Reaction player must finish playing.");
        }

        [UnityTest]
        public IEnumerator ReactionIntegration_DoubleActivation_BlockedDuringReaction()
        {
            var level = CreateTestLevel();
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f, reactionDelay: 0.1f);
            presenter.StartPuzzle();
            yield return new WaitForSeconds(0.2f);

            var initialFlips = presenter.CurrentState.RemainingFlips;
            var panelA = GetPanelAtCoordinate(new PanelCoordinate(3, 3));
            var posA = RectTransformUtility.WorldToScreenPoint(testCamera, panelA.transform.position);

            pointerInput.SimulatePress(posA);
            yield return null;
            Assert.That(presenter.IsPresenting, Is.True);

            // Second press during reaction playback must be blocked
            var panelB = GetPanelAtCoordinate(new PanelCoordinate(3, 2));
            var posB = RectTransformUtility.WorldToScreenPoint(testCamera, panelB.transform.position);
            pointerInput.SimulatePress(posB);
            yield return new WaitForSeconds(0.6f);

            Assert.That(presenter.CurrentState.RemainingFlips, Is.EqualTo(initialFlips - 1),
                "Exactly one flip consumed; second activation blocked during reaction.");
        }

        [UnityTest]
        public IEnumerator ReactionIntegration_PreviewEvents_NoOpMappings_PreserveTiming()
        {
            ReactionSettings.Default.Validate();
            // Preview events map to Idle with zero duration — no added delay beyond previewSeconds
            Assert.That(ReactionMap.Map(new PreviewStarted(1, new LevelId("t"))), Is.EqualTo(FreddyReaction.Idle));
            Assert.That(ReactionMap.Map(new PreviewCompleted(2)), Is.EqualTo(FreddyReaction.Idle));
            Assert.That(ReactionSettings.Default.DurationFor(FreddyReaction.Idle), Is.EqualTo(0f));

            var level = CreateTestLevel();
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f);

            var eventOrder = new System.Collections.Generic.List<string>();
            presenter.EventPresented += (evt, seq) =>
            {
                if (evt is PreviewStarted) eventOrder.Add("PreviewStarted");
                if (evt is PreviewCompleted) eventOrder.Add("PreviewCompleted");
            };

            presenter.StartPuzzle();
            yield return null;
            Assert.That(presenter.IsInputEnabled, Is.False);

            yield return new WaitForSeconds(0.3f);

            Assert.That(eventOrder, Is.EqualTo(new[] { "PreviewStarted", "PreviewCompleted" }).AsCollection);
            Assert.That(presenter.IsInputEnabled, Is.True, "Input enables after PreviewCompleted presentation finishes.");
        }

        [UnityTest]
        public IEnumerator ReactionIntegration_MidReactionRestart_CancelsSequenceAndResets()
        {
            var level = CreateTestLevel();
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f, reactionDelay: 0.3f);

            var allPresented = new System.Collections.Generic.List<DomainEvent>();
            presenter.EventPresented += (evt, seq) => allPresented.Add(evt);

            presenter.StartPuzzle();
            yield return new WaitForSeconds(0.2f);

            // Flip the Key panel so Freddy reaches KeyReaction with the key prop visible.
            var keyPanel = GetPanelAtCoordinate(new PanelCoordinate(0, 0));
            var screenPos = RectTransformUtility.WorldToScreenPoint(testCamera, keyPanel.transform.position);
            pointerInput.SimulatePress(screenPos);
            yield return null;

            // Bounded loop until the Key reaction (with visible key prop) has been presented.
            var deadline = Time.realtimeSinceStartup + 5f;
            while (!freddyView.IsKeyPropVisible && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }
            Assert.That(freddyView.IsKeyPropVisible, Is.True,
                "Precondition: key prop visible with Freddy in a non-Idle state before restart.");

            // Record the old session boundary as a count (domain sequence numbers restart with a
            // new session, so sequence values cannot be compared across the restart boundary).
            var countBeforeRestart = allPresented.Count;

            // Restart mid-reaction.
            presenter.RestartPuzzle();

            // Immediately — before yielding a frame — restart must have synchronously reset
            // Freddy to Idle and hidden the stale key prop. Note: IsPlaying may already reflect
            // the fresh PreviewStarted sequence that RestartPuzzle legitimately starts, so it is
            // not asserted here; old-sequence cancellation is proven via the event stream below.
            Assert.That(freddyView.CurrentReaction, Is.EqualTo(FreddyReaction.Idle),
                "Freddy reset to Idle synchronously during restart, before any frame yields.");
            Assert.That(freddyView.IsKeyPropVisible, Is.False,
                "Stale key prop hidden synchronously during restart, before any frame yields.");

            // Let the fresh preview complete.
            yield return new WaitForSeconds(0.3f);

            // Exactly two events appended: the fresh session's PreviewStarted (sequence 0 — the
            // fresh-session initial sequence) and PreviewCompleted (sequence 1 — the next).
            // These exact type/count/sequence assertions prove no remaining old flip events were
            // presented after restart.
            Assert.That(allPresented.Count, Is.EqualTo(countBeforeRestart + 2),
                "Fresh preview adds exactly two events; no stale events from the cancelled sequence.");
            var freshStarted = allPresented[allPresented.Count - 2];
            var freshCompleted = allPresented[allPresented.Count - 1];
            Assert.That(freshStarted, Is.TypeOf<PreviewStarted>());
            Assert.That(freshStarted.Sequence, Is.EqualTo(0),
                "Fresh session PreviewStarted carries the fresh-session initial sequence.");
            Assert.That(freshCompleted, Is.TypeOf<PreviewCompleted>());
            Assert.That(freshCompleted.Sequence, Is.EqualTo(1),
                "Fresh session PreviewCompleted carries the next sequence.");
        }

        [UnityTest]
        public IEnumerator ReactionIntegration_Restart_NoDuplicateSubscriptions()
        {
            var level = CreateTestLevel();
            var loader = new TestLevelLoader(level);
            presenter.Configure(boardView, hudView, loader, pointerInput, reactionPlayer, freddyView, previewDuration: 0.1f, reactionDelay: 0.01f);

            var presentedCount = 0;
            presenter.EventPresented += (evt, seq) => presentedCount++;

            presenter.StartPuzzle();
            yield return new WaitForSeconds(0.2f);
            var countAfterFirst = presentedCount;

            presenter.RestartPuzzle();
            yield return new WaitForSeconds(0.2f);
            var countAfterRestart = presentedCount;

            // Restart must present exactly one fresh PreviewStarted + PreviewCompleted pair,
            // with no duplicated subscriptions multiplying the event counts.
            Assert.That(countAfterRestart - countAfterFirst, Is.EqualTo(2),
                "Restart adds exactly one preview pair; no duplicate event subscriptions.");

            var keyPanel = GetPanelAtCoordinate(new PanelCoordinate(0, 0));
            var pos = RectTransformUtility.WorldToScreenPoint(testCamera, keyPanel.transform.position);
            pointerInput.SimulatePress(pos);
            yield return new WaitForSeconds(0.5f);

            var revealedCount = 0;
            // Re-subscribe to count; if subscriptions duplicated, this would over-count.
            // Instead verify via existing counter behavior: exactly one PanelRevealed per flip.
            var tempCount = 0;
            presenter.EventPresented += (evt, seq) => { if (evt is PanelRevealed) tempCount++; };
            var panelB = GetPanelAtCoordinate(new PanelCoordinate(1, 1));
            var posB = RectTransformUtility.WorldToScreenPoint(testCamera, panelB.transform.position);
            pointerInput.SimulatePress(posB);
            yield return new WaitForSeconds(0.5f);
            Assert.That(tempCount, Is.EqualTo(1), "Exactly one PanelRevealed presented per flip after restarts.");
        }

        private PanelView GetPanelAtCoordinate(PanelCoordinate coordinate)
        {
            foreach (var kvp in boardView.Panels)
                if (kvp.Key.Equals(coordinate))
                    return kvp.Value;
            return null;
        }

        private static LevelDefinition CreateTestLevel(int initialFlips = 4)
        {
            var document = new LevelDocument
            {
                schemaVersion = 1,
                levelId = "test-level",
                levelVersion = 1,
                width = 4,
                height = 4,
                initialFlips = initialFlips,
                previewSeconds = 3f,
                panels = new System.Collections.Generic.List<PanelDocument>()
            };
            for (var y = 0; y < 4; y++)
            for (var x = 0; x < 4; x++)
                document.panels.Add(new PanelDocument { x = x, y = y, content = "Empty" });
            document.panels[0] = new PanelDocument { x = 0, y = 0, content = "Key" };
            document.panels[1] = new PanelDocument { x = 1, y = 0, content = "Exit" };
            document.panels[2] = new PanelDocument { x = 2, y = 0, content = "ExtraFlip" };
            return LevelDefinitionFactory.Create(document);
        }

        private sealed class TestLevelLoader : ILevelLoader
        {
            private readonly LevelDefinition level;
            public TestLevelLoader(LevelDefinition level) => this.level = level;
            public LevelDefinition Load() => level;
        }

        private sealed class TestPointerInput : IPointerInput
        {
            public event System.Action<Vector2> PointerPressed;
            public bool IsEnabled { get; set; } = true;

            public void SimulatePress(Vector2 position)
            {
                if (IsEnabled)
                    PointerPressed?.Invoke(position);
            }
        }
    }
}
