using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace OrbitalFrontier
{
    public sealed class StoryMissionManager : MonoBehaviour
    {
        static readonly string[] AnchorNames = {
            "Core Room", "Security Terminal", "03 - HolographicTable",
            "02 - SecurityTerminal", "Bridge Room : HoloTable"
        };
        static readonly string[] Targets = {
            "Reaktor pulti", "Bort kompyuteri", "Yoqilg‘i pulti", "Aloqa terminali", "Chiqish shlyuzi"
        };
        static readonly string[] Titles = {
            "1-VAZIFA: Stansiya asosiy reaktorini ishga tushiring.",
            "2-VAZIFA: Bort kompyuterini tekshiring va shlyuzni oching.",
            "3-VAZIFA: Falcon 9 raketasiga suyuq kislorod va kerosin quying.",
            "4-VAZIFA: Kosmodrom dispetcheridan uchishga ruxsat oling.",
            "5-VAZIFA: Falcon 9 kemasiga o‘tiring va kosmosga uching!"
        };
        static readonly string[] Instructions = {
            "Ko‘rsatkich bo‘ylab generator zaliga boring va quvvat pultida [E] ni bosing.",
            "Boshqaruv xonasidagi kompyuterga boring va [E] bilan diagnostika qiling.",
            "Yoqilg‘i pultiga boring va [E] bilan klapanlarni oching.",
            "Aloqa terminaliga boring va [E] bilan parvoz kodini tasdiqlang.",
            "Chiqish shlyuziga boring va [F] bilan raketaga o‘ting."
        };

        readonly Transform[] anchors = new Transform[5];
        CharacterController player;
        MissionWaypoint waypoint;
        TMP_Text panel;
        TMP_Text prompt;
        TMP_Text notice;
        int step;
        bool busy;
        float nextSearch;
        float noticeUntil;

        public static void Ensure(Scene scene)
        {
            if (Object.FindObjectOfType<StoryMissionManager>() != null) return;
            GameObject root = new GameObject("O‘zbekcha syujet missiyalari");
            SceneManager.MoveGameObjectToScene(root, scene);
            root.AddComponent<StoryMissionManager>();
        }

        void Awake()
        {
            var canvasObject = new GameObject("Missiya ekrani", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            panel = Text(canvas.transform, "Joriy vazifa", new Vector2(0, 1), new Vector2(18, -18),
                new Vector2(780, 200), 27, TextAlignmentOptions.TopLeft);
            prompt = Text(canvas.transform, "Tugma ko‘rsatmasi", new Vector2(.5f, 0), new Vector2(0, 90),
                new Vector2(850, 70), 32, TextAlignmentOptions.Center);
            notice = Text(canvas.transform, "Natija", new Vector2(.5f, 0), new Vector2(0, 180),
                new Vector2(1100, 80), 31, TextAlignmentOptions.Center);
            TMP_Text marker = Text(canvas.transform, "Yo‘l ko‘rsatkichi", new Vector2(.5f, .5f), Vector2.zero,
                new Vector2(530, 70), 28, TextAlignmentOptions.Center);
            marker.color = new Color(.25f, 1f, .9f);
            waypoint = gameObject.AddComponent<MissionWaypoint>();
            waypoint.canvas = canvas;
            waypoint.marker = marker;
            Refresh();
        }

        void Update()
        {
            if (Time.time >= nextSearch)
            {
                nextSearch = Time.time + 1f;
                if (player == null) player = Object.FindObjectOfType<CharacterController>();
                if (player != null) waypoint.player = player.transform;
                FindAnchors();
                waypoint.target = anchors[step];
                waypoint.destinationName = Targets[step];
            }
            if (notice != null && Time.time > noticeUntil && !busy) notice.text = "";
            if (player == null || anchors[step] == null || busy) return;
            float distance = Vector3.Distance(player.transform.position, anchors[step].position);
            prompt.text = distance <= 4.5f ? (step == 4 ? "[F] — Raketaga o‘tish" : "[E] — Vazifani bajarish") : "";
            if (distance > 4.5f) return;
            if (step == 4 && Input.GetKeyDown(KeyCode.F)) SceneManager.LoadScene("RocketLaunchScene");
            else if (step < 4 && Input.GetKeyDown(KeyCode.E)) StartCoroutine(CompleteStep());
        }

        IEnumerator CompleteStep()
        {
            busy = true;
            prompt.text = "";
            if (step == 2)
            {
                for (int i = 0; i <= 100; i += 4)
                {
                    notice.text = "Yoqilg‘i quyilmoqda: " + i + "%";
                    yield return new WaitForSeconds(.2f);
                }
            }
            if (step == 0)
            {
                GameObject lamp = new GameObject("Reaktor ishga tushdi");
                lamp.transform.position = anchors[step].position + Vector3.up * 2f;
                Light light = lamp.AddComponent<Light>();
                light.type = LightType.Point;
                light.range = 9f;
                light.intensity = 3f;
                light.color = new Color(.4f, 1f, .7f);
            }
            if (step == 1)
            {
                Show("Diagnostika yakunlandi: Barcha tizimlar soz");
                OpenNearbyDoor();
            }
            else if (step == 3) Show("Dispetcher: Parvozga ruxsat berildi! Start maydonchasiga chiqing");
            else Show("Vazifa bajarildi");
            var tone = anchors[step].GetComponent<TerminalTone>();
            if (tone == null) tone = anchors[step].gameObject.AddComponent<TerminalTone>();
            tone.Play();
            step++;
            Refresh();
            busy = false;
        }

        void Show(string message) { notice.text = message; noticeUntil = Time.time + 5f; }

        void OpenNearbyDoor()
        {
            Transform nearest = null;
            float distance = 15f;
            foreach (Transform candidate in Object.FindObjectsOfType<Transform>(true))
            {
                if (candidate.name != "Door" || !candidate.gameObject.scene.name.StartsWith("Spaceship")) continue;
                if (candidate.GetComponentInChildren<Renderer>() == null) continue;
                float current = Vector3.Distance(candidate.position, anchors[1].position);
                if (current < distance) { nearest = candidate; distance = current; }
            }
            if (nearest != null) StartCoroutine(OpenDoor(nearest));
        }

        IEnumerator OpenDoor(Transform door)
        {
            Vector3 start = door.position;
            Vector3 end = start + Vector3.up * 3f;
            float elapsed = 0;
            while (elapsed < 1.5f && door != null)
            {
                elapsed += Time.deltaTime;
                door.position = Vector3.Lerp(start, end, Mathf.Clamp01(elapsed / 1.5f));
                yield return null;
            }
        }

        void Refresh()
        {
            panel.text = Titles[step] + "\n" + Instructions[step] + "\nBajarildi: " + step + " / 5";
            if (waypoint != null) { waypoint.target = anchors[step]; waypoint.destinationName = Targets[step]; }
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
                    break;
                }
            }
        }

        static TMP_Text Text(Transform parent, string name, Vector2 anchor, Vector2 offset,
            Vector2 size, float fontSize, TextAlignmentOptions alignment)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(parent, false);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = offset;
            rect.sizeDelta = size;
            TMP_Text text = obj.GetComponent<TMP_Text>();
            TMP_FontAsset font = UzbekFont.Get();
            if (font != null) text.font = font;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            return text;
        }
    }
}
