using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace OrbitalFrontier
{
    /// <summary>Attaches the new mission loop to the original HDRP Spaceship scene without changing its assets.</summary>
    public sealed class SpaceshipMissionBridge : MonoBehaviour
    {
        static readonly string[] AnchorNames = { "Security Terminal", "Core Room", "Bridge Room : HoloTable" };
        readonly Transform[] anchors = new Transform[3];
        readonly Light[] statusLights = new Light[3];
        readonly TerminalTone[] tones = new TerminalTone[3];
        MissionManager manager;
        CharacterController player;
        TMP_Text prompt;
        float nextSearch;

        public static void Ensure(Scene scene)
        {
            if (Object.FindObjectOfType<SpaceshipMissionBridge>() != null) return;
            GameObject obj = new GameObject("Orbital Frontier — asl sahna missiyalari");
            SceneManager.MoveGameObjectToScene(obj, scene);
            obj.AddComponent<SpaceshipMissionBridge>();
        }

        void Awake()
        {
            Canvas canvas = MakeCanvas();
            prompt = MakeText(canvas.transform, "O‘zaro ta’sir", new Vector2(0, 95), new Vector2(900, 70), 30, TextAlignmentOptions.Center);
            manager = gameObject.AddComponent<MissionManager>();
            manager.objectiveText = MakeText(canvas.transform, "Vazifalar", new Vector2(20, -20), new Vector2(570, 250), 25, TextAlignmentOptions.TopLeft);
            manager.noticeText = MakeText(canvas.transform, "Xabar", new Vector2(0, -230), new Vector2(1100, 75), 30, TextAlignmentOptions.Center);
        }

        void Update()
        {
            if (Time.time >= nextSearch)
            {
                nextSearch = Time.time + 1f;
                if (player == null) player = Object.FindObjectOfType<CharacterController>();
                FindAnchors();
            }
            if (player == null || manager == null) return;
            Camera view = Camera.main;
            if (view == null) view = player.GetComponentInChildren<Camera>();
            Transform eye = view != null ? view.transform : player.transform;
            int nearby = -1;
            float nearest = 4.5f;
            for (int i = 0; i < anchors.Length; i++)
            {
                if (anchors[i] == null || !anchors[i].gameObject.activeInHierarchy) continue;
                float distance = Vector3.Distance(player.transform.position, anchors[i].position);
                if (distance < nearest)
                {
                    Vector3 direction = (anchors[i].position - eye.position).normalized;
                    if (Vector3.Dot(eye.forward, direction) > -.1f) { nearby = i; nearest = distance; }
                }
            }
            if (prompt != null)
            {
                prompt.text = nearby < 0 ? "" : nearby == 2 && manager.AllComplete ? "[F] Raketani uchirish" :
                    manager.IsComplete(nearby) ? "Vazifa bajarilgan" : "[E] Vazifani bajarish";
            }
            if (nearby < 0) return;
            if (nearby == 2 && manager.AllComplete && Input.GetKeyDown(KeyCode.F)) manager.TryLaunch();
            else if (!manager.IsComplete(nearby) && Input.GetKeyDown(KeyCode.E))
            {
                manager.Complete(nearby);
                if (tones[nearby] != null) tones[nearby].Play();
                if (statusLights[nearby] != null) statusLights[nearby].color = Color.green;
            }
        }

        void FindAnchors()
        {
            Transform[] all = Object.FindObjectsOfType<Transform>(true);
            for (int i = 0; i < anchors.Length; i++)
            {
                if (anchors[i] != null) continue;
                foreach (Transform candidate in all)
                {
                    if (candidate.name != AnchorNames[i] || !candidate.gameObject.scene.name.StartsWith("Spaceship")) continue;
                    anchors[i] = candidate;
                    GameObject status = new GameObject("Missiya holati chirog‘i");
                    status.transform.SetParent(candidate, false);
                    status.transform.localPosition = new Vector3(0, 1.5f, 0);
                    Light light = status.AddComponent<Light>();
                    light.type = LightType.Point;
                    light.range = 2.5f;
                    light.intensity = 2f;
                    light.color = manager.IsComplete(i) ? Color.green : new Color(1f, .48f, .05f);
                    statusLights[i] = light;
                    tones[i] = candidate.gameObject.AddComponent<TerminalTone>();
                    break;
                }
            }
        }

        static Canvas MakeCanvas()
        {
            GameObject obj = new GameObject("Orbital Frontier — o‘zbekcha missiya HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = obj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = obj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            return canvas;
        }

        static TMP_Text MakeText(Transform parent, string name, Vector2 position, Vector2 size, float fontSize, TextAlignmentOptions alignment)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(parent, false);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            if (alignment == TextAlignmentOptions.TopLeft)
            {
                rect.anchorMin = new Vector2(0, 1);
                rect.anchorMax = new Vector2(0, 1);
                rect.pivot = new Vector2(0, 1);
            }
            TMP_Text label = obj.GetComponent<TMP_Text>();
            TMP_FontAsset uzbekFont = UzbekFont.Get();
            if (uzbekFont != null) label.font = uzbekFont;
            label.fontSize = fontSize;
            label.alignment = alignment;
            label.color = Color.white;
            return label;
        }
    }
}
