using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace OrbitalFrontier.EditorTools
{
    public static class OrbitalFrontierSceneBuilder
    {
        const string Root = "Assets/OrbitalFrontier";
        const string StationPath = Root + "/Scenes/StationScene.unity";
        const string LaunchPath = Root + "/Scenes/RocketLaunchScene.unity";

        [MenuItem("Orbital Frontier/Yaratish: ikkita sahna")]
        public static void Build()
        {
            EnsureFolder(Root);
            EnsureFolder(Root + "/Scenes");
            EnsureFolder(Root + "/Materials");
            BuildStation();
            BuildLaunch();
            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            AppendScene(scenes, StationPath);
            AppendScene(scenes, LaunchPath);
            EditorBuildSettings.scenes = scenes.ToArray();
            EditorSceneManager.OpenScene(StationPath);
            AssetDatabase.SaveAssets();
            Debug.Log("Orbital Frontier sahnalari yaratildi: " + StationPath + " va " + LaunchPath);
        }

        static void AppendScene(List<EditorBuildSettingsScene> scenes, string path)
        {
            foreach (EditorBuildSettingsScene scene in scenes) if (scene.path == path) return;
            scenes.Add(new EditorBuildSettingsScene(path, true));
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        static Material Material(string name, Color color, bool emissive = false)
        {
            string path = Root + "/Materials/" + name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            Shader shader = Shader.Find("HDRP/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            material = new Material(shader) { name = name };
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            else material.color = color;
            if (emissive && material.HasProperty("_EmissiveColor")) material.SetColor("_EmissiveColor", color * 4f);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        static GameObject Block(string name, Vector3 position, Vector3 scale, Material material, PrimitiveType primitive = PrimitiveType.Cube)
        {
            GameObject obj = GameObject.CreatePrimitive(primitive);
            obj.name = name;
            obj.transform.position = position;
            obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().sharedMaterial = material;
            return obj;
        }

        static void BuildStation()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Material floor = Material("Pol", new Color(.24f,.31f,.34f));
            Material wall = Material("Devor", new Color(.55f,.62f,.64f));
            Material steel = Material("Po‘lat", new Color(.16f,.23f,.27f));
            Material orange = Material("Ogohlantirish", new Color(.95f,.33f,.07f));
            Material light = Material("Chiroq", new Color(.55f,.91f,.96f), true);

            Block("Stansiya poli", new Vector3(0,-.2f,0), new Vector3(44,.4f,44), floor);
            Block("Shift", new Vector3(0,7,0), new Vector3(44,.3f,44), steel);
            Block("Chap devor", new Vector3(-22,3.5f,0), new Vector3(.4f,7,44), wall);
            Block("O‘ng devor", new Vector3(22,3.5f,0), new Vector3(.4f,7,44), wall);
            Block("Old devor", new Vector3(0,3.5f,-22), new Vector3(44,7,.4f), wall);
            Block("Orqa devor", new Vector3(0,3.5f,22), new Vector3(44,7,.4f), wall);
            for (int x = -16; x <= 16; x += 8)
            {
                Block("Shift chirog‘i", new Vector3(x,6.8f,0), new Vector3(4,.08f,.7f), light);
                Light lamp = new GameObject("Stansiya yoritgichi").AddComponent<Light>();
                lamp.type = LightType.Point;
                lamp.range = 17;
                lamp.intensity = 8;
                lamp.transform.position = new Vector3(x,6.3f,0);
            }
            for (int z = -12; z <= 12; z += 8)
                for (int x = -18; x <= 18; x += 9)
                    if (Mathf.Abs(x) > 13) Block("Uskuna shkafi", new Vector3(x,1.5f,z), new Vector3(1.2f,3,2.2f), steel);
            for (int i = 0; i < 3; i++)
                Block("Pol xavfsizlik chizig‘i", new Vector3(-12 + i * 12,.02f,-14), new Vector3(7,.025f,.18f), orange);

            GameObject managerObj = new GameObject("Missiyalar boshqaruvi");
            MissionManager manager = managerObj.AddComponent<MissionManager>();
            Canvas canvas = Canvas();
            manager.objectiveText = Text(canvas.transform, "Vazifalar", new Vector2(18,-18), new Vector2(510,210), 25, TextAlignmentOptions.TopLeft);
            manager.noticeText = Text(canvas.transform, "Xabar", new Vector2(0,-230), new Vector2(1000,80), 30, TextAlignmentOptions.Center);
            TMP_Text prompt = Text(canvas.transform, "O‘zaro ta’sir", new Vector2(0,90), new Vector2(800,80), 32, TextAlignmentOptions.Center);

            CreateTerminal("Elektr terminali", new Vector3(-12,1,-6), 0, false, manager, steel, orange, light);
            CreateTerminal("Yoqilg‘i terminali", new Vector3(0,1,-8), 1, false, manager, steel, orange, light);
            CreateTerminal("Aloqa terminali", new Vector3(12,1,-6), 2, false, manager, steel, orange, light);
            CreateTerminal("Raketa start pulti", new Vector3(0,1,-18), 0, true, manager, steel, orange, light);

            GameObject player = new GameObject("Astronavt — birinchi shaxs");
            player.transform.position = new Vector3(0,1,16);
            CharacterController cc = player.AddComponent<CharacterController>();
            cc.height = 1.8f; cc.radius = .35f; cc.center = new Vector3(0,.9f,0);
            StationPlayerController playerController = player.AddComponent<StationPlayerController>();
            GameObject eye = new GameObject("Ko‘z kamerasi");
            eye.transform.SetParent(player.transform);
            eye.transform.localPosition = new Vector3(0,1.6f,0);
            playerController.playerCamera = eye.AddComponent<Camera>();
            eye.AddComponent<AudioListener>();
            playerController.promptText = prompt;
            RenderSettings.ambientLight = new Color(.3f,.38f,.42f);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), StationPath);
        }

        static void CreateTerminal(string name, Vector3 position, int index, bool launch, MissionManager manager, Material body, Material pending, Material glow)
        {
            GameObject terminal = Block(name, position, new Vector3(2,2,1), body);
            InteractableTerminal component = terminal.AddComponent<InteractableTerminal>();
            component.missionManager = manager;
            component.missionIndex = index;
            component.launchControl = launch;
            GameObject screen = Block("Ekran", position + new Vector3(0,.35f,.52f), new Vector3(1.5f,.75f,.08f), pending);
            screen.transform.SetParent(terminal.transform, true);
            component.indicator = screen.GetComponent<Renderer>();
            GameObject led = Block("Holat chirog‘i", position + new Vector3(.73f,-.22f,.56f), new Vector3(.15f,.15f,.05f), glow);
            led.transform.SetParent(terminal.transform, true);
            GameObject caption = new GameObject("Ekran matni", typeof(TextMeshPro));
            caption.transform.SetParent(terminal.transform, true);
            caption.transform.position = position + new Vector3(-.67f,.42f,.59f);
            TextMeshPro captionText = caption.GetComponent<TextMeshPro>();
            captionText.text = launch ? "RAKETA STARTI" : index == 0 ? "ELEKTR TIZIMI" : index == 1 ? "YOQILG‘I KLAPANI" : "ALOQA ANTENNASI";
            captionText.fontSize = 2;
            captionText.rectTransform.sizeDelta = new Vector2(1.35f,.4f);
            captionText.color = Color.white;
            component.terminalTone = terminal.AddComponent<TerminalTone>();
        }

        static void BuildLaunch()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Material ground = Material("Start maydoni", new Color(.3f,.33f,.33f));
            Material white = Material("Raketa korpusi", new Color(.82f,.85f,.87f));
            Material dark = Material("Dvigatel", new Color(.1f,.14f,.18f));
            Material orange = Material("Start belgisi", new Color(.93f,.28f,.04f));
            Material steel = Material("Start minorasi", new Color(.28f,.33f,.37f));
            Block("Yer", new Vector3(0,-3,0), new Vector3(500,.5f,500), ground);
            Block("Start platformasi", new Vector3(0,-2,0), new Vector3(24,1,24), steel);
            Block("Start minorasi", new Vector3(-9,17,0), new Vector3(2,34,2), steel);
            for (int i = 4; i <= 28; i += 6) Block("Xizmat yo‘lagi", new Vector3(-5,i,0), new Vector3(8,.2f,2), steel);
            GameObject rocket = new GameObject("OF-1 Raketa");
            rocket.transform.position = new Vector3(0,0,0);
            GameObject body = Block("Birinchi bosqich", new Vector3(0,10,0), new Vector3(2.7f,20,2.7f), white, PrimitiveType.Cylinder);
            body.transform.SetParent(rocket.transform, true);
            GameObject upper = Block("Ikkinchi bosqich", new Vector3(0,23,0), new Vector3(2.1f,7,2.1f), white, PrimitiveType.Cylinder);
            upper.transform.SetParent(rocket.transform, true);
            GameObject nose = Block("Kapsula", new Vector3(0,28,0), new Vector3(2.2f,3,2.2f), orange, PrimitiveType.Capsule);
            nose.transform.SetParent(rocket.transform, true);
            for (int i = 0; i < 4; i++)
            {
                float angle = i * Mathf.PI / 2f;
                GameObject nozzle = Block("Dvigatel soplosi", new Vector3(Mathf.Cos(angle)*.75f,-.5f,Mathf.Sin(angle)*.75f), new Vector3(.65f,1.4f,.65f), dark, PrimitiveType.Cylinder);
                nozzle.transform.SetParent(rocket.transform, true);
            }
            Rigidbody rb = rocket.AddComponent<Rigidbody>();
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            RocketController controller = rocket.AddComponent<RocketController>();
            controller.engineSound = rocket.AddComponent<AudioSource>();
            GameObject fx = new GameObject("Dvigatel olovi");
            fx.transform.SetParent(rocket.transform);
            fx.transform.localPosition = new Vector3(0,-1.2f,0);
            fx.transform.localRotation = Quaternion.Euler(90,0,0);
            ParticleSystem flame = fx.AddComponent<ParticleSystem>();
            var main = flame.main; main.playOnAwake = false; main.startLifetime = .6f; main.startSpeed = 12f; main.startSize = 2f; main.startColor = new Color(1f,.35f,.02f);
            var emission = flame.emission; emission.rateOverTime = 180;
            var shape = flame.shape; shape.shapeType = ParticleSystemShapeType.Cone; shape.angle = 10f;
            controller.engineFlame = flame;
            GameObject smokeObj = new GameObject("Dvigatel tutuni");
            smokeObj.transform.position = Vector3.zero;
            ParticleSystem smoke = smokeObj.AddComponent<ParticleSystem>();
            main = smoke.main; main.playOnAwake = false; main.startLifetime = 3f; main.startSpeed = 4f; main.startSize = 4f; main.startColor = new Color(.32f,.34f,.36f,.65f);
            emission = smoke.emission; emission.rateOverTime = 75;
            shape = smoke.shape; shape.shapeType = ParticleSystemShapeType.Cone; shape.angle = 28f;
            controller.engineSmoke = smoke;
            GameObject cameraObj = new GameObject("Start kamerasi");
            cameraObj.transform.position = new Vector3(0,9,30);
            controller.chaseCamera = cameraObj.AddComponent<Camera>();
            cameraObj.AddComponent<AudioListener>();
            Canvas canvas = Canvas();
            controller.telemetryText = Text(canvas.transform, "Telemetriya", new Vector2(18,-18), new Vector2(620,230), 28, TextAlignmentOptions.TopLeft);
            controller.countdownText = Text(canvas.transform, "Orqaga sanash", new Vector2(0,0), new Vector2(600,150), 70, TextAlignmentOptions.Center);
            GameObject sunObj = new GameObject("Quyosh");
            Light sun = sunObj.AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 5; sunObj.transform.rotation = Quaternion.Euler(45,-35,0);
            RenderSettings.ambientLight = new Color(.45f,.5f,.55f);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), LaunchPath);
        }

        static Canvas Canvas()
        {
            GameObject obj = new GameObject("O‘zbekcha interfeys", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = obj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = obj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920,1080);
            return canvas;
        }

        static TMP_Text Text(Transform parent, string name, Vector2 position, Vector2 size, float fontSize, TextAlignmentOptions alignment)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(parent, false);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            if (alignment == TextAlignmentOptions.TopLeft) { rect.anchorMin = new Vector2(0,1); rect.anchorMax = new Vector2(0,1); rect.pivot = new Vector2(0,1); }
            TMP_Text text = obj.GetComponent<TMP_Text>();
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            return text;
        }
    }
}
