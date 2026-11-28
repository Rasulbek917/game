using OrbitalFrontier;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class CosmodromeBuilder
{
    const string ScenePath = "Assets/OrbitalFrontier/Scenes/RocketLaunchScene.unity";
    const string MaterialFolder = "Assets/OrbitalFrontier/Materials";
    static int materialIndex;

    [MenuItem("Tools/Build Cosmodrome")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        foreach (GameObject root in scene.GetRootGameObjects()) Object.DestroyImmediate(root);
        if (!AssetDatabase.IsValidFolder(MaterialFolder)) AssetDatabase.CreateFolder("Assets/OrbitalFrontier", "Materials");
        materialIndex = 0;

        Material concrete = Mat(new Color(.31f, .33f, .35f));
        Material metal = Mat(new Color(.13f, .18f, .22f));
        Material white = Mat(new Color(.77f, .81f, .82f));
        Material orange = Mat(new Color(.87f, .31f, .08f));
        Material soil = Mat(new Color(.19f, .20f, .17f));

        Block("Yer va ufq", new Vector3(0, -5, 0), new Vector3(800, 1, 800), soil);
        Block("Beton maydoncha chap", new Vector3(-12, -.6f, 0), new Vector3(18, 1, 42), concrete);
        Block("Beton maydoncha o‘ng", new Vector3(12, -.6f, 0), new Vector3(18, 1, 42), concrete);
        Block("Beton maydoncha old", new Vector3(0, -.6f, 14), new Vector3(6, 1, 14), concrete);
        Block("Beton maydoncha orqa", new Vector3(0, -.6f, -14), new Vector3(6, 1, 14), concrete);
        Block("Olov kanali chap devor", new Vector3(-2.8f, -1.8f, 0), new Vector3(.8f, 2.8f, 14), concrete);
        Block("Olov kanali o‘ng devor", new Vector3(2.8f, -1.8f, 0), new Vector3(.8f, 2.8f, 14), concrete);
        Block("Olov kanali tagi", new Vector3(0, -3.1f, 0), new Vector3(6.4f, .4f, 14), metal);
        for (int i = -2; i <= 2; i++)
        {
            Block("Himoya to‘sig‘i", new Vector3(i * 8, 1, -20), new Vector3(5.5f, 2, .8f), concrete);
            Block("Himoya to‘sig‘i", new Vector3(i * 8, 1, 20), new Vector3(5.5f, 2, .8f), concrete);
        }

        GameObject tower = new GameObject("Metall xizmat minorasi");
        for (int x = -1; x <= 1; x += 2)
        for (int z = -1; z <= 1; z += 2)
            Block("Minora ustuni", new Vector3(-10 + x * 1.5f, 37, z * 1.5f), new Vector3(.5f, 74, .5f), metal, tower.transform);
        for (int y = 3; y < 74; y += 5)
        {
            Block("Minora qavati", new Vector3(-10, y, 0), new Vector3(4.5f, .25f, 4.5f), metal, tower.transform);
            Block("Minora panjarasi", new Vector3(-10, y + .8f, -2), new Vector3(4.5f, 1.4f, .15f), metal, tower.transform);
        }
        GameObject armPivot = new GameObject("Ajraladigan minora ko‘prigi");
        armPivot.transform.position = new Vector3(-9, 50, 0);
        Block("Aylanadigan ko‘prik", new Vector3(-4.5f, 50, 0), new Vector3(9, .5f, 2), metal, armPivot.transform);
        Block("Yonilg‘i quvuri", new Vector3(-4.5f, 50.5f, .7f), new Vector3(9, .25f, .25f), orange, armPivot.transform);

        Block("Boshqaruv bunkeri", new Vector3(36, 2, 20), new Vector3(14, 6, 10), concrete);
        Block("Bunker oynasi", new Vector3(36, 3.5f, 14.9f), new Vector3(10, 2, .15f), metal);
        Block("Radar ustuni", new Vector3(-38, 10, 18), new Vector3(1.5f, 20, 1.5f), metal);
        GameObject radar = new GameObject("Aylanuvchi radar");
        radar.transform.position = new Vector3(-38, 21, 18);
        Block("Radar antennasi", new Vector3(-38, 21, 18), new Vector3(8, .3f, 3), white, radar.transform);
        radar.AddComponent<CosmodromeRadar>();

        GameObject rocket = new GameObject("Falcon 9 raketasi");
        GameObject falconPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Rocket/spacex_falcon_9_block_4.5.glb");
        if (falconPrefab != null)
        {
            GameObject model = Object.Instantiate(falconPrefab, rocket.transform);
            model.name = "SpaceX Falcon 9 modeli";
            Bounds bounds = ModelBounds(model);
            if (bounds.size.z > bounds.size.y && bounds.size.z > bounds.size.x) model.transform.rotation = Quaternion.Euler(-90, 0, 0);
            else if (bounds.size.x > bounds.size.y) model.transform.rotation = Quaternion.Euler(0, 0, 90);
            bounds = ModelBounds(model);
            model.transform.localScale *= 70f / Mathf.Max(.01f, bounds.size.y);
            bounds = ModelBounds(model);
            model.transform.position += Vector3.up * (0.3f - bounds.min.y);
            var collider = rocket.AddComponent<CapsuleCollider>();
            collider.center = new Vector3(0, 35, 0);
            collider.height = 70;
            collider.radius = 2.5f;
        }
        else
        {
            Block("Birinchi bosqich", new Vector3(0, 11, 0), new Vector3(3, 20, 3), white, rocket.transform, PrimitiveType.Cylinder);
            Block("Ikkinchi bosqich", new Vector3(0, 25, 0), new Vector3(2.3f, 8, 2.3f), white, rocket.transform, PrimitiveType.Cylinder);
            Block("Raketa uchi", new Vector3(0, 30, 0), new Vector3(2.4f, 4, 2.4f), orange, rocket.transform, PrimitiveType.Capsule);
        }
        var body = rocket.AddComponent<Rigidbody>();
        body.interpolation = RigidbodyInterpolation.Interpolate;
        var flight = rocket.AddComponent<RocketController>();
        flight.requireStartKey = true;
        flight.cameraTargetHeight = 35f;
        flight.cameraDistance = 90f;
        rocket.AddComponent<RocketPilotInput>().rocket = flight;
        flight.swingArm = armPivot.transform;
        flight.engineSound = rocket.AddComponent<AudioSource>();
        flight.engineFlame = Particles("Dvigatel olovi", rocket.transform, new Vector3(0, 0, 0), .7f, 18f, 180, new Color(1, .32f, .02f));
        flight.engineSmoke = Particles("Qalin tutun", null, Vector3.zero, 3f, 5f, 65, new Color(.38f, .4f, .42f, .65f));

        GameObject cameraObject = new GameObject("Parvoz kamerasi");
        cameraObject.transform.position = new Vector3(35, 14, 55);
        var camera = cameraObject.AddComponent<Camera>();
        camera.tag = "MainCamera";
        cameraObject.AddComponent<AudioListener>();
        flight.chaseCamera = camera;
        GameObject sun = new GameObject("Ufqdaki quyosh");
        sun.transform.rotation = Quaternion.Euler(25, -35, 0);
        var sunlight = sun.AddComponent<Light>();
        sunlight.type = LightType.Directional;
        sunlight.intensity = 1.5f;
        var sky = cameraObject.AddComponent<CosmodromeSky>();
        sky.rocket = flight;
        sky.sun = sunlight;
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.PI * .5f;
            GameObject lamp = new GameObject("Tungi projektor");
            lamp.transform.position = new Vector3(Mathf.Cos(a) * 28, 14, Mathf.Sin(a) * 28);
            lamp.transform.LookAt(new Vector3(0, 16, 0));
            Light light = lamp.AddComponent<Light>();
            light.type = LightType.Spot;
            light.range = 65;
            light.spotAngle = 48;
            light.intensity = 3500;
        }
        var canvas = new GameObject("O‘zbekcha parvoz ekrani", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        flight.telemetryText = Label(canvas.transform, "Parvoz ko‘rsatkichlari", new Vector2(20, -20), 30);
        flight.countdownText = Label(canvas.transform, "Orqaga sanash", new Vector2(450, -300), 68);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Kosmodrom yaratildi: " + ScenePath);
    }

    static Material Mat(Color color)
    {
        string path = MaterialFolder + "/Cosmodrome_" + materialIndex++ + ".mat";
        Material saved = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (saved != null) return saved;
        Shader shader = Shader.Find("HDRP/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var material = new Material(shader);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        else material.color = color;
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    static Bounds ModelBounds(GameObject model)
    {
        Renderer[] renderers = model.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return new Bounds(model.transform.position, Vector3.one);
        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
        return bounds;
    }

    static GameObject Block(string name, Vector3 position, Vector3 scale, Material material, Transform parent = null, PrimitiveType type = PrimitiveType.Cube)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.position = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        if (parent != null) obj.transform.SetParent(parent, true);
        return obj;
    }

    static ParticleSystem Particles(string name, Transform parent, Vector3 position, float lifetime, float speed, float rate, Color color)
    {
        GameObject obj = new GameObject(name);
        if (parent != null) obj.transform.SetParent(parent, false);
        obj.transform.position = position;
        obj.transform.rotation = Quaternion.Euler(90, 0, 0);
        var particles = obj.AddComponent<ParticleSystem>();
        var main = particles.main;
        main.playOnAwake = false;
        main.startLifetime = lifetime;
        main.startSpeed = speed;
        main.startSize = lifetime;
        main.startColor = color;
        var emission = particles.emission;
        emission.rateOverTime = rate;
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        return particles;
    }

    static TMP_Text Label(Transform parent, string name, Vector2 position, float size)
    {
        var obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        var rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(850, 220);
        var label = obj.GetComponent<TMP_Text>();
        label.fontSize = size;
        label.color = Color.white;
        return label;
    }
}
