using System;
using System.Collections;
using System.Collections.Generic;
using FlipFlopFreddy.Domain;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace FlipFlopFreddy.Unity
{
    /// <summary>Isolated WP-0109 presentation. Domain advances first; animation only presents it.</summary>
    public sealed class DiscoveryPrototypeView : MonoBehaviour
    {
        [SerializeField] private GameObject freddyPrefab;
        [SerializeField] private Shader surfaceShader;
        private DiscoverySession session;
        private UnityPointerInput pointer;
        private Camera boardCamera;
        private JourneyCameraRig cameraRig;
        private readonly List<TextMesh> worldLabels = new List<TextMesh>();
        private Transform board, freddy;
        private Animator animator;
        private Text heading, progress, message, actionLabel;
        private Button action, restart;
        private GraphicRaycaster uiRaycaster;
        private readonly List<RaycastResult> uiHits = new List<RaycastResult>();
        private readonly List<Material> materials = new List<Material>();
        private readonly List<Tile> tiles = new List<Tile>();
        private Material teal, gold, coral, sand, water, dark, white;
        private Material rock, wood, woodLight, shallows;
        private UnityEngine.Rendering.AmbientMode previousAmbientMode;
        private Color previousAmbientLight;
        private bool lightingConfigured;
        private Font font;
        private bool busy;

        private Vector3 freddyRest;
        private float cameraSpan;
        private sealed class Tile
        {
            public int Row, Lane;
            public Transform Root;
            public Renderer Renderer;
            public Collider Collider;
            public TextMesh Label;
        }
        public DiscoverySession Session => session;
        public bool IsBusy => busy;
        public JourneyCameraRig CameraRig => cameraRig;
        public void Configure(GameObject prefab, Shader shader) { freddyPrefab = prefab; surfaceShader = shader; }

        private void Start()
        {
            session = new DiscoverySession();
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (surfaceShader == null) surfaceShader = Shader.Find("Universal Render Pipeline/Lit");
            if (surfaceShader == null) throw new InvalidOperationException("Journey surface shader is missing.");
            teal = Mat(new Color(.08f, .57f, .58f)); gold = Mat(new Color(1f, .73f, .16f));
            coral = Mat(new Color(.88f, .23f, .22f)); sand = Mat(new Color(.91f, .78f, .50f));
            water = Mat(new Color(.05f, .24f, .35f)); dark = Mat(new Color(.035f, .12f, .17f)); white = Mat(Color.white);
            rock = Mat(new Color(.22f, .32f, .34f)); wood = Mat(new Color(.40f, .22f, .10f));
            woodLight = Mat(new Color(.68f, .43f, .21f)); shallows = Mat(new Color(.10f, .43f, .48f));
            var cameraObject = new GameObject("Journey Camera"); cameraObject.transform.SetParent(transform);
            boardCamera = cameraObject.AddComponent<Camera>(); boardCamera.orthographic = true;
            cameraRig = cameraObject.AddComponent<JourneyCameraRig>();
            boardCamera.clearFlags = CameraClearFlags.SolidColor; boardCamera.backgroundColor = new Color(.035f, .12f, .17f);
            boardCamera.rect = new Rect(0, .15f, 1, .76f);
            boardCamera.transform.position = new Vector3(0, 12, -9);
            boardCamera.transform.LookAt(Vector3.zero);
            cameraObject.AddComponent<AudioListener>();
            var lightObject = new GameObject("Journey Sun"); lightObject.transform.SetParent(transform);
            var sun = lightObject.AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 1.35f;
            sun.color = new Color(1f, .93f, .81f);
            sun.shadows = LightShadows.Soft; sun.shadowStrength = .7f; sun.shadowBias = .03f;
            sun.transform.rotation = Quaternion.Euler(42, -35, 0);
            previousAmbientMode = RenderSettings.ambientMode; previousAmbientLight = RenderSettings.ambientLight;
            lightingConfigured = true;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.40f, .49f, .57f);
            CreateHud();
            pointer = new UnityPointerInput(); pointer.IsEnabled = true; pointer.PointerPressed += OnPointer;
            BuildRound();
        }

        private Material Mat(Color color)
        {
            var m = new Material(surfaceShader); m.color = color;
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", .22f);
            materials.Add(m); return m;
        }
        private GameObject Shape(string name, PrimitiveType type, Transform parent, Vector3 position, Vector3 scale, Material material)
        {
            var go = GameObject.CreatePrimitive(type); go.name = name; go.transform.SetParent(parent, false);
            go.transform.localPosition = position; go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            return go;
        }
        private TextMesh WorldText(string text, Vector3 position, Transform parent)
        {
            var go = new GameObject(text); go.transform.SetParent(parent, false); go.transform.localPosition = position;
            go.transform.rotation = boardCamera.transform.rotation;
            var label = go.AddComponent<TextMesh>(); label.text = text; label.font = font;
            label.fontSize = 64; label.characterSize = .045f; label.anchor = TextAnchor.MiddleCenter;
            label.color = Color.white; label.GetComponent<Renderer>().sharedMaterial = font.material;
            worldLabels.Add(label);
            return label;
        }
        private GameObject Detail(string name, PrimitiveType type, Transform parent, Vector3 position, Vector3 scale, Material material)
        {
            var go = Shape(name, type, parent, position, scale, material);
            var collider = go.GetComponent<Collider>();
            if (collider != null) collider.enabled = false;
            return go;
        }
        private void Island(string name, Vector3 center, Material top)
        {
            center.y = 0;
            Detail(name + " shallows", PrimitiveType.Cylinder, board, center + Vector3.down * .46f, new Vector3(2.25f, .015f, 2.25f), shallows);
            Detail(name + " rock foundation", PrimitiveType.Cylinder, board, center + Vector3.down * .28f, new Vector3(1.85f, .43f, 1.85f), rock);
            Detail(name + " sloped shore", PrimitiveType.Sphere, board, center + Vector3.down * .05f, new Vector3(2.05f, .65f, 2.05f), sand);
            Detail(name, PrimitiveType.Cylinder, board, center + Vector3.up * .20f, new Vector3(1.7f, .15f, 1.7f), top);
        }
        private Vector3 StonePosition(int row, int lane) => new Vector3((row - (session.Round.Rows - 1) * .5f) * 1.75f, .2f, (lane - 1) * 1.8f);

        private void BuildRound()
        {
            StopAllCoroutines(); busy = false;
            if (board != null) { board.gameObject.SetActive(false); Destroy(board.gameObject); }
            tiles.Clear(); worldLabels.Clear();
            board = new GameObject("Discovery Board").transform; board.SetParent(transform, false);
            var start = StonePosition(-1, 1); var finish = StonePosition(session.Round.Rows, 1);
            cameraSpan = finish.x - start.x + 2.6f;
            Shape("Lagoon", PrimitiveType.Cube, board, new Vector3(0, -.6f, 0), new Vector3(cameraSpan + 4, .25f, 12), water);
            Island("START island", start, sand);
            Island("FINISH island", finish, gold);
            WorldText("o", start + new Vector3(0, .1f, -1.3f), board);
            WorldText("*", finish + Vector3.up * .65f, board);
            for (var r = 0; r < session.Round.Rows; r++) for (var l = 0; l < 3; l++)
            {
                var pos = StonePosition(r, l);
                Detail("Stone foundation", PrimitiveType.Cube, board, pos + Vector3.down * .47f, new Vector3(1.22f, .94f, 1.22f), rock);
                var go = Shape("Stone " + r + "/" + l, PrimitiveType.Cube, board, pos, new Vector3(1.35f, .3f, 1.35f), teal);
                var label = WorldText("?", pos + Vector3.up * .32f, board);
                tiles.Add(new Tile { Row = r, Lane = l, Root = go.transform, Renderer = go.GetComponent<Renderer>(), Collider = go.GetComponent<Collider>(), Label = label });
            }
            freddy = new GameObject("Freddy movement wrapper").transform; freddy.SetParent(board, false);
            freddyRest = start + Vector3.up * .15f; freddy.localPosition = freddyRest;
            if (freddyPrefab != null)
            {
                var model = Instantiate(freddyPrefab, freddy); model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.Euler(0, 180, 0);
                animator = model.GetComponentInChildren<Animator>();
                if (animator != null) { animator.applyRootMotion = false; animator.cullingMode = AnimatorCullingMode.AlwaysAnimate; }
                var renderers = model.GetComponentsInChildren<Renderer>();
                if (renderers.Length > 0)
                {
                    var bounds = renderers[0].bounds; foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);
                    var scale = 1.55f / Mathf.Max(.01f, bounds.size.y); model.transform.localScale *= scale;
                    model.transform.localPosition = new Vector3(0, (freddy.position.y - bounds.min.y) * scale, 0);
                }
            }
            else
            {
                // Tests may omit the asset; the Editor builder requires the accepted prefab.
                Shape("Test character", PrimitiveType.Capsule, freddy, Vector3.up * .65f, new Vector3(.5f, .65f, .5f), gold);
                animator = null;
            }
            React("Freddy_Idle");
            cameraRig.Configure(boardCamera, freddy, cameraSpan);
            message.text = "Reach the * destination. Searches and crossings cost 1 flip. Water needs a plank.\nSearch hidden caches or choose > to advance; completed rows close behind you.";
            actionLabel.text = "START DISCOVERY"; action.gameObject.SetActive(true);
            Refresh();
        }
        private void Update()
        {
            if (boardCamera == null || session == null) return;
            heading.text = "Right-drag: rotate  |  Wheel: zoom  |  R: reset view  |  V: " +
                (cameraRig.FreddyView ? "Board View" : "Freddy View") + "  |  Left-click: flip";
            foreach (var tile in tiles)
            {
                var selected = !busy && session.CanFlip(tile.Row, tile.Lane);
                var pulse = selected ? 1f + .035f * Mathf.Sin(Time.unscaledTime * 5) : 1f;
                if (!busy) tile.Root.localScale = new Vector3(1.35f, .3f, 1.35f) * pulse;
            }
        }
        private void LateUpdate()
        {
            foreach (var label in worldLabels)
                if (label != null) label.transform.rotation = boardCamera.transform.rotation;
        }
        private void Refresh()
        {
            progress.text = "SET 1  •  ROUND " + (session.RoundIndex + 1) + "/" + session.RoundCount + "  —  " + session.Round.Title +
                "\nPROGRESS " + session.CompletedRows + "/" + session.Round.Rows + " rows     FLIPS " + session.RemainingFlips +
                "     PLANKS " + session.Planks + "     ROUNDS COMPLETE " + session.CompletedRounds;
            restart.interactable = !busy;
            foreach (var tile in tiles)
            {
                var shown = session.IsRevealed(tile.Row, tile.Lane);
                var crossing = tile.Lane == 1;
                var effect = shown || crossing ? session.Round.Effect(tile.Row, tile.Lane) : DiscoveryEffect.Dry;
                tile.Renderer.sharedMaterial = shown ? (effect == DiscoveryEffect.Hazard ? coral : gold) :
                    crossing ? (effect == DiscoveryEffect.Water ? water : sand) : tile.Row == session.CompletedRows ? teal : dark;
                tile.Label.text = crossing ? (effect == DiscoveryEffect.Water ? (shown ? "=" : "~") : ">") :
                    shown ? (effect == DiscoveryEffect.Energy ? "+" : effect == DiscoveryEffect.Plank ? "=" : "!") :
                    session.Round.Hint(tile.Row) == DiscoveryHint.Supplies ? "?" : "!?";

            }
        }
        private void OnPointer(Vector2 screen)
        {
            if (UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.rightButton.isPressed) return;
            if (busy || session.Phase != DiscoveryPhase.Playing) return;
            uiHits.Clear();
            uiRaycaster.Raycast(new PointerEventData(EventSystem.current) { position = screen }, uiHits);
            if (uiHits.Count != 0) return;
            if (!Physics.Raycast(boardCamera.ScreenPointToRay(screen), out var hit, 100)) return;
            foreach (var tile in tiles)
                if (hit.collider == tile.Collider) { TryFlip(tile.Row, tile.Lane); return; }
        }
        public bool TryFlip(int row, int lane)
        {
            if (busy || session == null) return false;
            var result = session.Flip(row, lane);
            if (!result.Accepted)
            {
                if (result.Rejection == DiscoveryRejection.BlockedWater) message.text = "WATER NEEDS A PLANK — Search the supplies for a plank.\nNo flip spent. You can search both caches before crossing.";
                return false;
            }
            StartCoroutine(PresentFlip(tiles.Find(t => t.Row == row && t.Lane == lane), result));
            return true;
        }
        public void PrimaryAction()
        {
            if (busy) return;
            if (session.Phase == DiscoveryPhase.Ready)
            {
                session.Start(); action.gameObject.SetActive(false);
                message.text = "Search a hidden cache or choose > in the highlighted row. Each action costs 1 flip.";
                Refresh();
            }
            else if (session.Phase == DiscoveryPhase.Lost) { session.RetryRound(); BuildRound(); }
            else if (session.SetComplete) { session.RestartSet(); BuildRound(); }
            else if (session.NextRound()) BuildRound();
        }
        public void RestartSet()
        {
            if (busy || session == null) return;
            session.RestartSet(); BuildRound();
        }
        private IEnumerator PresentFlip(Tile tile, DiscoveryOutcome result)
        {
            busy = true; action.gameObject.SetActive(false); restart.interactable = false; React("Freddy_Anticipation");
            for (var t = 0f; t < 1; t += Time.unscaledDeltaTime / .35f)
            { tile.Root.localRotation = Quaternion.Euler(0, 0, t * 180); yield return null; }
            tile.Root.localRotation = Quaternion.identity; Refresh();
            var safe = result.Moved;
            var from = freddyRest;
            var to = safe ? StonePosition(tile.Row, tile.Lane) + Vector3.up * .2f : from;
            React(safe ? "Freddy_ExtraFlip" : "Freddy_Empty");
            message.text = OutcomeText(result);
            if (safe) Trail(from, to);
            for (var t = 0f; t < 1; t += Time.unscaledDeltaTime / .6f)
            {
                freddy.localPosition = Vector3.Lerp(from, to, Mathf.SmoothStep(0, 1, t)) +
                    (safe ? Vector3.up * Mathf.Sin(t * Mathf.PI) * .45f : Vector3.zero);
                yield return null;
            }
            freddyRest = to; freddy.localPosition = to;
            if (result.Phase == DiscoveryPhase.Won)
            {
                var finish = StonePosition(session.Round.Rows, 1) + Vector3.up * .15f;
                Trail(to, finish);
                for (var t = 0f; t < 1; t += Time.unscaledDeltaTime / .5f)
                { freddy.localPosition = Vector3.Lerp(to, finish, t) + Vector3.up * Mathf.Sin(t * Mathf.PI) * .4f; yield return null; }
                freddyRest = finish; freddy.localPosition = finish;
                React("Freddy_Win");
                message.text = session.SetComplete ? "SET COMPLETE! You guided Freddy across all three rounds!" :
                    "YOU WIN! Freddy reached FINISH. Next round unlocked!";
                yield return Celebrate();
                actionLabel.text = session.SetComplete ? "PLAY SET AGAIN" : "NEXT ROUND";
                action.gameObject.SetActive(true);
            }
            else if (result.Phase == DiscoveryPhase.Lost)
            {
                React("Freddy_Loss");
                message.text = OutcomeText(result) + "\nOUT OF FLIPS — FINISH NOT REACHED. Retry: conserve flips or search for energy.";
                actionLabel.text = "RETRY THIS ROUND"; action.gameObject.SetActive(true);
            }
            else
            {
                yield return new WaitForSecondsRealtime(.3f); React("Freddy_Idle");
                if (session.RemainingFlips <= session.Round.Rows - session.CompletedRows)
                    message.text += "\nLOW FLIPS — consider energy or conserve your remaining searches.";
            }
            busy = false; Refresh();
        }
        public string StatusText => message == null ? "" : message.text;
        public Vector3 FreddyPosition => freddy == null ? Vector3.zero : freddy.position;
        private static string OutcomeText(DiscoveryOutcome outcome)
        {
            var description = outcome.Effect == DiscoveryEffect.Energy ? "ENERGY: -1 search +2 energy" :
                outcome.Effect == DiscoveryEffect.Plank ? "PLANK: -1 flip, +1 plank" :
                outcome.Effect == DiscoveryEffect.Hazard ? "HAZARD: -1 search, -1 extra flip (floor 0)" :
                outcome.Effect == DiscoveryEffect.Water ? "BRIDGE BUILT: -1 flip, -1 plank" : "CROSSING: -1 flip";
            return description + " (net " + outcome.FlipDelta.ToString("+0;-0;0") + " flips). " +
                (outcome.Moved ? "Freddy advances." : "Freddy stays. Choose your next action.");
        }
        private void Trail(Vector3 from, Vector3 to)
        {
            // A solid deck links the stone centers, including diagonal crossings.
            // Its top aligns with the stones; endpoints overlap them without gaps.
            from.y = to.y = .27f;
            var direction = to - from;
            var deck = Shape("Crossed route", PrimitiveType.Cube, board, (from + to) * .5f,
                new Vector3(.55f, .16f, direction.magnitude + .08f), wood);
            deck.transform.localRotation = Quaternion.LookRotation(direction, Vector3.up);
            // Presentation only: never intercept a click aimed at the next stone.
            deck.GetComponent<Collider>().enabled = false;
            // Cancel the deck's non-uniform scale so detail dimensions stay in world units.
            var details = new GameObject("Bridge details").transform;
            details.SetParent(deck.transform, false);
            var size = deck.transform.localScale;
            details.localScale = new Vector3(1 / size.x, 1 / size.y, 1 / size.z);
            var length = size.z;
            var count = Mathf.CeilToInt(length / .23f);
            for (var i = 0; i < count; i++)
                Detail("Bridge plank", PrimitiveType.Cube, details,
                    new Vector3(0, .095f, -length * .5f + (i + .5f) * length / count),
                    new Vector3(.64f, .03f, length / count * .91f), i % 2 == 0 ? woodLight : sand);
            foreach (var side in new[] { -.23f, .23f })
            {
                Detail("Bridge beam", PrimitiveType.Cube, details, new Vector3(side, -.12f, 0), new Vector3(.09f, .16f, length), wood);
                foreach (var end in new[] { -.32f, .32f })
                    Detail("Bridge support", PrimitiveType.Cylinder, details, new Vector3(side, -.43f, length * end), new Vector3(.11f, .43f, .11f), wood);
            }
        }
        private IEnumerator Celebrate()
        {
            var pieces = new List<Transform>();
            for (var i = 0; i < 30; i++)
                pieces.Add(Shape("Confetti", PrimitiveType.Cube, board, Vector3.zero, new Vector3(.10f, .03f, .16f), i % 2 == 0 ? gold : teal).transform);
            for (var t = 0f; t < 2; t += Time.unscaledDeltaTime)
            {
                freddy.localPosition = freddyRest + Vector3.up * Mathf.Abs(Mathf.Sin(t * Mathf.PI * 3)) * .4f;
                for (var i = 0; i < pieces.Count; i++)
                {
                    pieces[i].localPosition = freddyRest + new Vector3(Mathf.Sin(i * 2.4f) * (1 + t), 3f - t * 1.3f + (i % 5) * .1f, Mathf.Cos(i * 2.4f) * (1 + t));
                    pieces[i].Rotate(80 * Time.unscaledDeltaTime, 110 * Time.unscaledDeltaTime, 60 * Time.unscaledDeltaTime);
                }
                yield return null;
            }
            freddy.localPosition = freddyRest;
            foreach (var piece in pieces) Destroy(piece.gameObject);
        }
        private void React(string state) { if (animator != null) animator.Play(state, 0, 0); }

        private void CreateHud()
        {
            var eventGo = new GameObject("Journey EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule)); eventGo.transform.SetParent(transform);
            var go = new GameObject("Journey HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)); go.transform.SetParent(transform);
            go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 800); scaler.matchWidthOrHeight = .5f;
            uiRaycaster = go.GetComponent<GraphicRaycaster>();
            // The board camera clears only its viewport. Opaque HUD bands must repaint
            // the remaining pixels each frame so changing text never leaves trails.
            HudBackground(go.transform, "Header background", new Vector2(0, .91f), Vector2.one);
            HudBackground(go.transform, "Footer background", Vector2.zero, new Vector2(1, .15f));
            var legend = HudText(go.transform, "Clue legend", new Vector2(.01f, .15f), new Vector2(.99f, .19f), 16);
            legend.text = "? supplies   !? risky debris   |   + energy   = plank/bridge   ! hazard   ~ water   > cross   * destination";
            heading = HudText(go.transform, "Title", new Vector2(.02f, .965f), new Vector2(.98f, 1), 21);
            progress = HudText(go.transform, "Progress", new Vector2(.02f, .91f), new Vector2(.98f, .965f), 20);
            progress.rectTransform.anchorMax = new Vector2(.98f, .953f);
            message = HudText(go.transform, "Instructions", new Vector2(.02f, .055f), new Vector2(.98f, .15f), 19);
            action = HudButton(go.transform, "Primary", new Vector2(.26f, .003f), new Vector2(.74f, .055f), PrimaryAction, out actionLabel);
            restart = HudButton(go.transform, "Restart", new Vector2(.80f, .003f), new Vector2(.98f, .055f), RestartSet, out var restartLabel);
            restartLabel.text = "RESTART SET";
        }
        private Text HudText(Transform parent, string name, Vector2 min, Vector2 max, int size)
        {
            var go = new GameObject(name, typeof(RectTransform)); go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>(); rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = rect.offsetMax = Vector2.zero;
            var text = go.AddComponent<Text>(); text.font = font; text.fontSize = size; text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter; text.raycastTarget = false;
            text.resizeTextForBestFit = true; text.resizeTextMinSize = 12; text.resizeTextMaxSize = size;
            return text;
        }
        private void HudBackground(Transform parent, string name, Vector2 min, Vector2 max)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image)); go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>(); rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = rect.offsetMax = Vector2.zero;
            var image = go.GetComponent<Image>(); image.color = new Color(.025f, .08f, .11f); image.raycastTarget = false;
        }
        private Button HudButton(Transform parent, string name, Vector2 min, Vector2 max, UnityEngine.Events.UnityAction callback, out Text label)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button)); go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>(); rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = rect.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = new Color(.08f, .42f, .46f);
            var button = go.GetComponent<Button>(); button.onClick.AddListener(callback);
            label = HudText(go.transform, "Label", Vector2.zero, Vector2.one, 18); return button;
        }
        private void OnDestroy()
        {
            if (lightingConfigured) { RenderSettings.ambientMode = previousAmbientMode; RenderSettings.ambientLight = previousAmbientLight; }
            if (pointer != null) { pointer.PointerPressed -= OnPointer; pointer.Dispose(); }
            foreach (var material in materials) if (material != null) Destroy(material);
        }
    }
}
