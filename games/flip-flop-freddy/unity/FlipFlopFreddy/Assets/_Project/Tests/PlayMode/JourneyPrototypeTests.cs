using System.Collections;
using System.Linq;
using FlipFlopFreddy.Domain;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FlipFlopFreddy.Unity.Tests
{
    public sealed class JourneyPrototypeTests
    {
        private GameObject root;
        private JourneyPrototypeView view;
        private float oldTimeScale;
        [UnitySetUp] public IEnumerator Setup()
        {
            oldTimeScale = Time.timeScale;
            root = new GameObject("Journey test");
            view = root.AddComponent<JourneyPrototypeView>();
#if UNITY_EDITOR
            view.Configure(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Project/Art/Characters/Freddy/Prefabs/Freddy_SelectedPlaceholder.prefab"),
                Shader.Find("Universal Render Pipeline/Lit"));
#endif
            yield return null;
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            Time.timeScale = oldTimeScale;
            Object.Destroy(root);
            yield return null;
        }
        [UnityTest] public IEnumerator SceneInitializesAndPreviewBlocksInput()
        {
            Assert.That(view.Session.Phase, Is.EqualTo(JourneyPhase.Preview));
            Assert.That(view.TryFlip(0, 1), Is.False);
            Assert.That(root.GetComponentsInChildren<Camera>().Length, Is.EqualTo(1));
            Assert.That(root.GetComponentInChildren<Camera>().rect.height, Is.GreaterThanOrEqualTo(.75f));
            Assert.That(root.GetComponentsInChildren<UnityEngine.UI.Button>().Length, Is.EqualTo(2));
            yield return null;
        }
        [UnityTest] public IEnumerator GuidedPreviewReturnsControlAndConcealsRoute()
        {
            view.PrimaryAction();
            Assert.That(view.IsBusy, Is.True);
            Assert.That(view.TryFlip(0, 1), Is.False);
            yield return new WaitForSecondsRealtime(1);
            if (System.Environment.GetEnvironmentVariable("FREDDY_CAPTURE_JOURNEY") == "1")
                ScreenCapture.CaptureScreenshot(System.IO.Path.GetFullPath(System.IO.Path.Combine(
                    UnityEngine.Application.dataPath, "../../../builds/journey-preview.png")));
            yield return new WaitForSecondsRealtime(5.5f);
            Assert.That(view.IsBusy, Is.False);
            Assert.That(view.Session.Phase, Is.EqualTo(JourneyPhase.Playing));
            Assert.That(view.Session.IsRevealed(0, 1), Is.False);
            Assert.That(view.Session.RemainingFlips, Is.EqualTo(5));
        }
        [UnityTest] public IEnumerator CameraControlsClampResetAndNeverChangePuzzleState()
        {
            var rig = view.CameraRig;
            var camera = root.GetComponentInChildren<Camera>();
            Assert.That(camera.orthographic, Is.False);
            rig.Rotate(1000); rig.ChangeZoom(-100);
            Assert.That(rig.Yaw, Is.EqualTo(60)); Assert.That(rig.Zoom, Is.EqualTo(.8f));
            rig.Rotate(-1000); rig.ChangeZoom(100);
            Assert.That(rig.Yaw, Is.EqualTo(-60)); Assert.That(rig.Zoom, Is.EqualTo(1.4f));
            rig.ToggleFreddyView(); yield return null;
            Assert.That(rig.FreddyView, Is.True);
            var character = root.transform.Find("Journey Board/Freddy movement wrapper");
            Assert.That(character.GetComponentsInChildren<Renderer>().All(r => !r.enabled), Is.True);
            rig.ResetView(); yield return null;
            Assert.That(rig.FreddyView, Is.False);
            Assert.That(rig.Yaw, Is.EqualTo(25)); Assert.That(rig.Zoom, Is.EqualTo(1));
            Assert.That(character.GetComponentsInChildren<Renderer>().Any(r => r.enabled), Is.True);
            Assert.That(view.Session.Phase, Is.EqualTo(JourneyPhase.Preview));
            Assert.That(view.Session.RemainingFlips, Is.EqualTo(5));
            Assert.That(view.Session.TotalScore, Is.Zero);
            foreach (var renderer in root.GetComponentsInChildren<Renderer>().Where(r => r.name.StartsWith("Stone ") || r.name == "START island" || r.name == "FINISH island"))
            {
                var point = camera.WorldToViewportPoint(renderer.bounds.center);
                Assert.That(point.z, Is.GreaterThan(0));
                Assert.That(point.x, Is.InRange(0f, 1f)); Assert.That(point.y, Is.InRange(0f, 1f));
            }
        }
        [UnityTest] public IEnumerator MouseKeyboardCameraControlsRespectFocusAndBoardBounds()
        {
            var rig = view.CameraRig;
            var center = root.GetComponentInChildren<Camera>().pixelRect.center;
            rig.HandleInput(center, new Vector2(50, 0), true, true, 120, false, false, true);
            Assert.That(rig.Yaw, Is.EqualTo(34).Within(.01f));
            Assert.That(rig.Zoom, Is.EqualTo(.9f).Within(.01f));
            rig.HandleInput(center, Vector2.zero, false, false, 0, false, true, true);
            Assert.That(rig.FreddyView, Is.True);
            rig.HandleInput(center, new Vector2(100, 0), true, true, 120, true, true, false);
            Assert.That(rig.FreddyView, Is.True); Assert.That(rig.Yaw, Is.EqualTo(34).Within(.01f));
            rig.HandleInput(new Vector2(-1, -1), new Vector2(100, 0), true, true, 120, false, false, true);
            Assert.That(rig.Yaw, Is.EqualTo(34).Within(.01f)); Assert.That(rig.Zoom, Is.EqualTo(.9f).Within(.01f));
            rig.HandleInput(center, Vector2.zero, false, false, 0, true, false, true);
            Assert.That(rig.FreddyView, Is.False); Assert.That(rig.Yaw, Is.EqualTo(25)); Assert.That(rig.Zoom, Is.EqualTo(1));
            Assert.That(view.Session.RemainingFlips, Is.EqualTo(5));
            yield return null;
        }
        [UnityTest] public IEnumerator AnimationBlocksDoubleFlipAndRestartThenReturnsControl()
        {
            view.Session.CompletePreview();
            Assert.That(view.TryFlip(0, 1), Is.True);
            Assert.That(view.IsBusy, Is.True);
            Assert.That(view.TryFlip(1, 0), Is.False);
            view.RestartSet();
            Assert.That(view.Session.CompletedRows, Is.EqualTo(1));
            yield return new WaitForSecondsRealtime(1.6f);
            Assert.That(view.IsBusy, Is.False);
            Assert.That(view.Session.CompletedRows, Is.EqualTo(1));
            view.RestartSet(); yield return null;
            Assert.That(view.Session.CompletedRows, Is.Zero);
            Assert.That(view.Session.Phase, Is.EqualTo(JourneyPhase.Preview));
            Assert.That(root.GetComponentsInChildren<Camera>().Length, Is.EqualTo(1));
        }
        [UnityTest] public IEnumerator WinCelebrationCompletesEvenWhenTimeScaleIsZero()
        {
            view.Session.CompletePreview(); view.Session.Flip(0, 1); view.Session.Flip(1, 0);
            Time.timeScale = 0;
            Assert.That(view.TryFlip(2, 2), Is.True);
            yield return new WaitForSecondsRealtime(4);
            Assert.That(view.IsBusy, Is.False);
            Assert.That(view.Session.Phase, Is.EqualTo(JourneyPhase.Won));
            view.PrimaryAction(); yield return null;
            Assert.That(view.Session.RoundIndex, Is.EqualTo(1));
            Assert.That(view.Session.Phase, Is.EqualTo(JourneyPhase.Preview));
            Assert.That(view.Session.TotalScore, Is.EqualTo(150));
        }
        [UnityTest] public IEnumerator SafeCrossingsCreateContinuousDecksAndResetRemovesThem()
        {
            view.Session.CompletePreview();
            var from = root.transform.Find("Journey Board/Freddy movement wrapper").position;
            Assert.That(view.TryFlip(0, 1), Is.True);
            yield return new WaitForSecondsRealtime(1.6f);
            var decks = root.GetComponentsInChildren<Transform>().Where(t => t.name == "Crossed route").ToArray();
            Assert.That(decks.Length, Is.EqualTo(1));
            var to = root.transform.Find("Journey Board/Freddy movement wrapper").position;
            from.y = to.y = .27f;
            var deck = decks[0];
            Assert.That(Vector3.Distance(deck.position, (from + to) * .5f), Is.LessThan(.01f));
            Assert.That(deck.localScale.z, Is.GreaterThanOrEqualTo(Vector3.Distance(from, to)));
            Assert.That(Vector3.Dot(deck.forward, (to - from).normalized), Is.GreaterThan(.99f));
            Assert.That(deck.GetComponent<Collider>().enabled, Is.False);
            Assert.That(deck.GetComponentsInChildren<Transform>().Count(t => t.name == "Bridge plank"), Is.GreaterThan(3));
            Assert.That(deck.GetComponentsInChildren<Transform>().Count(t => t.name == "Bridge support"), Is.EqualTo(4));
            Assert.That(deck.GetComponentsInChildren<Collider>().All(c => !c.enabled), Is.True);
            view.RestartSet(); yield return null;
            Assert.That(root.GetComponentsInChildren<Transform>().Count(t => t.name == "Crossed route"), Is.Zero);
            Assert.That(root.GetComponentsInChildren<Transform>().Count(t => t.name == "Bridge plank"), Is.Zero);
        }
        [UnityTest] public IEnumerator RaisedFoundationsAndShoreDetailsDoNotInterceptInput()
        {
            var foundations = root.GetComponentsInChildren<Transform>().Where(t => t.name == "Stone foundation").ToArray();
            Assert.That(foundations.Length, Is.EqualTo(9));
            foreach (var foundation in foundations)
            {
                Assert.That(foundation.GetComponent<Renderer>().bounds.min.y, Is.LessThan(-.475f));
                Assert.That(foundation.GetComponent<Renderer>().bounds.max.y, Is.GreaterThan(.05f));
                Assert.That(foundation.GetComponent<Collider>().enabled, Is.False);
            }
            var island = root.transform.Find("Journey Board/START island");
            Assert.That(island.GetComponent<Renderer>().bounds.max.y, Is.EqualTo(.35f).Within(.01f));
            Assert.That(root.GetComponentInChildren<Light>().shadows, Is.EqualTo(LightShadows.Soft));
            yield return null;
        }
        [UnityTest] public IEnumerator WrongStoneDoesNotBuildACrossing()
        {
            view.Session.CompletePreview();
            Assert.That(view.TryFlip(0, 0), Is.True);
            yield return new WaitForSecondsRealtime(1.6f);
            Assert.That(root.GetComponentsInChildren<Transform>().Count(t => t.name == "Crossed route"), Is.Zero);
            Assert.That(view.Session.CompletedRows, Is.Zero);
        }
    }
}
