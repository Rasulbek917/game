using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace OrbitalFrontier
{
    public static class OrbitalFrontierRuntimeBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void BuildFirstScene() { Build(SceneManager.GetActiveScene()); }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode) { Build(scene); }

        static void Build(Scene scene)
        {
            if (scene.name == "Spaceship") StoryMissionManager.Ensure(scene);
            if (scene.name == "StationScene" && Object.FindObjectOfType<MissionManager>() == null) BuildStation();
            if (scene.name == "RocketLaunchScene" && Object.FindObjectOfType<RocketController>() == null) BuildLaunch();
        }

        static Material MakeMaterial(Color color, bool glowing = false)
        {
            Shader shader = Shader.Find("HDRP/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            else material.color = color;
            if (glowing && material.HasProperty("_EmissiveColor")) material.SetColor("_EmissiveColor", color * 3f);
            return material;
        }

        static GameObject Block(string name, Vector3 position, Vector3 scale, Material material, PrimitiveType type = PrimitiveType.Cube)
        {
            GameObject obj = GameObject.CreatePrimitive(type);
            obj.name = name;
            obj.transform.position = position;
            obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().sharedMaterial = material;
            return obj;
        }

        static Canvas MakeCanvas()
        {
            GameObject obj = new GameObject("O‘zbekcha interfeys", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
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
            label.fontSize = fontSize;
            label.alignment = alignment;
            label.color = Color.white;
            return label;
        }

        static void BuildStation()
        {
            new GameObject("OrbitalFrontier Runtime Root");
            Material floor = MakeMaterial(new Color(.23f, .31f, .34f));
            Material wall = MakeMaterial(new Color(.55f, .63f, .67f));
            Material metal = MakeMaterial(new Color(.16f, .23f, .27f));
            Material orange = MakeMaterial(new Color(.94f, .36f, .08f));
            Material cyan = MakeMaterial(new Color(.16f, .82f, .91f), true);
            Block("Stansiya poli", new Vector3(0, -.2f, 0), new Vector3(44, .4f, 44), floor);
            Block("Shift", new Vector3(0, 7, 0), new Vector3(44, .3f, 44), metal);
            Block("Chap devor", new Vector3(-22, 3.5f, 0), new Vector3(.4f, 7, 44), wall);
            Block("O‘ng devor", new Vector3(22, 3.5f, 0), new Vector3(.4f, 7, 44), wall);
            Block("Old devor", new Vector3(0, 3.5f, -22), new Vector3(44, 7, .4f), wall);
            Block("Orqa devor", new Vector3(0, 3.5f, 22), new Vector3(44, 7, .4f), wall);
            for (int x = -16; x <= 16; x += 8)
            {
                Block("Shift chirog‘i", new Vector3(x, 6.75f, 0), new Vector3(4, .08f, .7f), cyan);
                GameObject lampObj = new GameObject("Yoritgich");
                lampObj.transform.position = new Vector3(x, 6.4f, 0);
                Light lamp = lampObj.AddComponent<Light>();
                lamp.type = LightType.Point;
                lamp.range = 18;
                lamp.intensity = 8;
            }
            for (int x = -18; x <= 18; x += 9)
                for (int z = -12; z <= 12; z += 8)
                    if (Mathf.Abs(x) > 13) Block("Uskuna shkafi", new Vector3(x, 1.5f, z), new Vector3(1.2f, 3, 2.2f), metal);

            Canvas canvas = MakeCanvas();
            GameObject managerObj = new GameObject("Missiyalar boshqaruvi");
            MissionManager manager = managerObj.AddComponent<MissionManager>();
            manager.objectiveText = MakeText(canvas.transform, "Vazifalar", new Vector2(20, -20), new Vector2(570, 250), 27, TextAlignmentOptions.TopLeft);
            manager.noticeText = MakeText(canvas.transform, "Xabar", new Vector2(0, -230), new Vector2(1100, 90), 32, TextAlignmentOptions.Center);
            TMP_Text prompt = MakeText(canvas.transform, "Ko‘rsatma", new Vector2(0, 100), new Vector2(900, 80), 32, TextAlignmentOptions.Center);
            CreateTerminal("Elektr terminali", new Vector3(-12, 1, -6), 0, false, manager, metal, orange, cyan);
            CreateTerminal("Yoqilg‘i terminali", new Vector3(0, 1, -8), 1, false, manager, metal, orange, cyan);
            CreateTerminal("Aloqa terminali", new Vector3(12, 1, -6), 2, false, manager, metal, orange, cyan);
            CreateTerminal("Raketa start pulti", new Vector3(0, 1, -18), 0, true, manager, metal, orange, cyan);

            GameObject player = new GameObject("Astronavt");
            player.transform.position = new Vector3(0, 1, 16);
            CharacterController character = player.AddComponent<CharacterController>();
            character.height = 1.8f;
            character.radius = .35f;
            character.center = new Vector3(0, .9f, 0);
            StationPlayerController controller = player.AddComponent<StationPlayerController>();
            GameObject eye = new GameObject("Ko‘z kamerasi");
            eye.transform.SetParent(player.transform);
            eye.transform.localPosition = new Vector3(0, 1.6f, 0);
            controller.playerCamera = eye.AddComponent<Camera>();
            controller.promptText = prompt;
            eye.AddComponent<AudioListener>();
            RenderSettings.ambientLight = new Color(.3f, .38f, .42f);
        }

        static void CreateTerminal(string name, Vector3 position, int index, bool launch, MissionManager manager, Material body, Material pending, Material glow)
        {
            GameObject terminal = Block(name, position, new Vector3(2, 2, 1), body);
            InteractableTerminal interactive = terminal.AddComponent<InteractableTerminal>();
            interactive.missionManager = manager;
            interactive.missionIndex = index;
            interactive.launchControl = launch;
            GameObject screen = Block("Ekran", position + new Vector3(0, .35f, .52f), new Vector3(1.5f, .75f, .08f), pending);
            screen.transform.SetParent(terminal.transform, true);
            interactive.indicator = screen.GetComponent<Renderer>();
            GameObject led = Block("Holat chirog‘i", position + new Vector3(.73f, -.22f, .56f), new Vector3(.15f, .15f, .05f), glow);
            led.transform.SetParent(terminal.transform, true);
            interactive.terminalTone = terminal.AddComponent<TerminalTone>();
        }

        static void BuildLaunch()
        {
            new GameObject("OrbitalFrontier Runtime Root");
            Material ground = MakeMaterial(new Color(.32f, .34f, .35f));
            Material white = MakeMaterial(new Color(.84f, .87f, .89f));
            Material steel = MakeMaterial(new Color(.24f, .29f, .34f));
            Material orange = MakeMaterial(new Color(.94f, .3f, .05f));
            Block("Yer", new Vector3(0, -3, 0), new Vector3(500, .5f, 500), ground);
            Block("Start maydonchasi", new Vector3(0, -2, 0), new Vector3(24, 1, 24), steel);
            Block("Start minorasi", new Vector3(-9, 17, 0), new Vector3(2, 34, 2), steel);
            for (int y = 4; y <= 28; y += 6) Block("Xizmat yo‘lagi", new Vector3(-5, y, 0), new Vector3(8, .2f, 2), steel);
            GameObject rocket = new GameObject("OF-1 Raketa");
            GameObject lower = Block("Birinchi bosqich", new Vector3(0, 10, 0), new Vector3(2.7f, 20, 2.7f), white, PrimitiveType.Cylinder);
            lower.transform.SetParent(rocket.transform, true);
            GameObject upper = Block("Ikkinchi bosqich", new Vector3(0, 23, 0), new Vector3(2.1f, 7, 2.1f), white, PrimitiveType.Cylinder);
            upper.transform.SetParent(rocket.transform, true);
            GameObject capsule = Block("Ekipaj kapsulasi", new Vector3(0, 28, 0), new Vector3(2.2f, 3, 2.2f), orange, PrimitiveType.Capsule);
            capsule.transform.SetParent(rocket.transform, true);
            for (int i = 0; i < 4; i++)
            {
                float angle = i * Mathf.PI / 2f;
                GameObject nozzle = Block("Dvigatel soplosi", new Vector3(Mathf.Cos(angle) * .75f, -.5f, Mathf.Sin(angle) * .75f), new Vector3(.65f, 1.4f, .65f), steel, PrimitiveType.Cylinder);
                nozzle.transform.SetParent(rocket.transform, true);
            }
            Rigidbody rigidbody = rocket.AddComponent<Rigidbody>();
            rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            RocketController controller = rocket.AddComponent<RocketController>();
            controller.engineSound = rocket.AddComponent<AudioSource>();
            GameObject flameObj = new GameObject("Dvigatel olovi");
            flameObj.transform.SetParent(rocket.transform);
            flameObj.transform.localPosition = new Vector3(0, -1.2f, 0);
            flameObj.transform.localRotation = Quaternion.Euler(90, 0, 0);
            ParticleSystem flame = flameObj.AddComponent<ParticleSystem>();
            var main = flame.main;
            main.playOnAwake = false;
            main.startLifetime = .6f;
            main.startSpeed = 12f;
            main.startSize = 2f;
            main.startColor = new Color(1, .36f, .03f);
            var emission = flame.emission;
            emission.rateOverTime = 180;
            flame.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            controller.engineFlame = flame;
            GameObject smokeObj = new GameObject("Dvigatel tutuni");
            ParticleSystem smoke = smokeObj.AddComponent<ParticleSystem>();
            main = smoke.main;
            main.playOnAwake = false;
            main.startLifetime = 3f;
            main.startSpeed = 4f;
            main.startSize = 4f;
            main.startColor = new Color(.32f, .35f, .36f, .65f);
            emission = smoke.emission;
            emission.rateOverTime = 75;
            smoke.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            controller.engineSmoke = smoke;
            GameObject cameraObj = new GameObject("Start kamerasi");
            cameraObj.transform.position = new Vector3(0, 9, 30);
            controller.chaseCamera = cameraObj.AddComponent<Camera>();
            cameraObj.AddComponent<AudioListener>();
            Canvas canvas = MakeCanvas();
            controller.telemetryText = MakeText(canvas.transform, "Telemetriya", new Vector2(20, -20), new Vector2(700, 250), 29, TextAlignmentOptions.TopLeft);
            controller.countdownText = MakeText(canvas.transform, "Orqaga sanash", Vector2.zero, new Vector2(600, 150), 75, TextAlignmentOptions.Center);
            GameObject sunObj = new GameObject("Quyosh");
            sunObj.transform.rotation = Quaternion.Euler(45, -35, 0);
            Light sun = sunObj.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 5;
            RenderSettings.ambientLight = new Color(.45f, .5f, .55f);
        }
    }
}
