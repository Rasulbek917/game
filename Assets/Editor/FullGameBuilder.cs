using System.Collections.Generic;
using CustomGame;
using OrbitalFrontier;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class FullGameBuilder
{
    const string ScenePath = "Assets/OrbitalFrontier/Scenes/CityToSpaceScene.unity";
    const string MaterialFolder = "Assets/OrbitalFrontier/CityMaterials";
    static readonly List<Renderer> smallDetails = new List<Renderer>();
    static readonly List<Light> smallLights = new List<Light>();
    static Material road, concrete, wall, glass, dark, blue, green, orange, white, metal;
    static TMP_FontAsset font;

    [MenuItem("Tools/Build Complete Space Game")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "CityToSpaceScene";
        if (!AssetDatabase.IsValidFolder(MaterialFolder)) AssetDatabase.CreateFolder("Assets/OrbitalFrontier", "CityMaterials");
        road = Mat("Asfalt", new Color(.1f, .12f, .14f));
        concrete = Mat("Beton", new Color(.36f, .38f, .39f));
        wall = Mat("Devor", new Color(.54f, .55f, .52f));
        glass = Mat("Oyna", new Color(.08f, .28f, .39f));
        dark = Mat("Qora", new Color(.025f, .04f, .055f));
        blue = Mat("Moviy", new Color(.04f, .55f, .85f));
        green = Mat("Yashil", new Color(.05f, .8f, .25f));
        orange = Mat("To‘q sariq", new Color(.9f, .3f, .05f));
        white = Mat("Oq", new Color(.78f, .81f, .8f));
        metal = Mat("Po‘lat", new Color(.16f, .2f, .23f));
        font = FontAsset();
        smallDetails.Clear(); smallLights.Clear();

        GroundAndCity();
        Transform[] missionTargets = StationAndTargets();
        GameObject gate = Cube("Kosmodrom darvozasi", new Vector3(0, 2.3f, 72), new Vector3(17, 4.6f, .6f), metal);
        GameObject rocketCamera;
        RocketController rocket = RocketAndPad(out rocketCamera);
        GameObject player = Player();
        Canvas canvas = UI();

        var flow = new GameObject("O‘zbekcha missiyalar").AddComponent<CityMissionFlow>();
        flow.player = player.transform;
        flow.destinations = missionTargets;
        flow.stationGate = gate;
        flow.rocket = rocket;
        flow.rocketCamera = rocketCamera;
        flow.objectiveText = Label(canvas.transform, "Joriy vazifa", new Vector2(20, -20), new Vector2(820, 200), 29, TextAlignmentOptions.TopLeft);
        flow.markerText = Label(canvas.transform, "Yo‘l ko‘rsatkich", Vector2.zero, new Vector2(560, 68), 31, TextAlignmentOptions.Center);
        flow.interactionText = Label(canvas.transform, "Amal", new Vector2(650, -900), new Vector2(650, 55), 29, TextAlignmentOptions.Center);
        flow.resultText = Label(canvas.transform, "Natija", new Vector2(480, -790), new Vector2(950, 65), 29, TextAlignmentOptions.Center);
        flow.statusLamps = new Renderer[4];
        for (int i = 1; i <= 3; i++)
        {
            Renderer lamp = Sphere("Holat chirog‘i", missionTargets[i].position + Vector3.up * 1.7f,
                new Vector3(.24f, .24f, .24f), orange).GetComponent<Renderer>();
            flow.statusLamps[i] = lamp;
        }
        NPCs(player.transform, player.GetComponentInChildren<Camera>(), canvas);
        var optimizer = new GameObject("Masofaga qarab sifatni boshqarish").AddComponent<HDRPOptimizer>();
        optimizer.viewer = player.transform;
        optimizer.distantDetails = smallDetails.ToArray();
        optimizer.distantLights = smallLights.ToArray();

        var sun = new GameObject("Quyosh").AddComponent<Light>();
        sun.type = LightType.Directional; sun.transform.rotation = Quaternion.Euler(48, -32, 0); sun.intensity = 10000f;
        sun.shadows = LightShadows.Soft; sun.shadowStrength = .85f;
        var fill = new GameObject("Shahar yumshoq yorug‘ligi").AddComponent<Light>();
        fill.type = LightType.Directional; fill.transform.rotation = Quaternion.Euler(55, 140, 0); fill.intensity = 2000f;
        string exposurePath = "Assets/OrbitalFrontier/CityExposure.asset";
        VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(exposurePath);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, exposurePath);
        }
        if (!profile.TryGet(out Exposure exposure))
        {
            exposure = profile.Add<Exposure>(true);
            AssetDatabase.AddObjectToAsset(exposure, profile);
        }
        exposure.mode.Override(ExposureMode.Fixed);
        exposure.fixedExposure.Override(13.8f);
        EditorUtility.SetDirty(exposure);
        if (!profile.TryGet(out Bloom bloom))
        {
            bloom = profile.Add<Bloom>(true);
            AssetDatabase.AddObjectToAsset(bloom, profile);
        }
        bloom.intensity.Override(.05f);
        EditorUtility.SetDirty(bloom);
        if (!profile.TryGet(out VisualEnvironment environment))
        {
            environment = profile.Add<VisualEnvironment>(true);
            AssetDatabase.AddObjectToAsset(environment, profile);
        }
        environment.skyType.Override((int)SkyType.Gradient);
        EditorUtility.SetDirty(environment);
        if (!profile.TryGet(out GradientSky sky))
        {
            sky = profile.Add<GradientSky>(true);
            AssetDatabase.AddObjectToAsset(sky, profile);
        }
        sky.top.Override(new Color(.15f, .34f, .59f));
        sky.middle.Override(new Color(.52f, .70f, .82f));
        sky.bottom.Override(new Color(.75f, .78f, .79f));
        sky.gradientDiffusion.Override(1.4f);
        sky.exposure.Override(13.8f);
        EditorUtility.SetDirty(sky);
        EditorUtility.SetDirty(profile);
        AssetDatabase.SaveAssets();
        Volume volume = new GameObject("Bir xil ekspozitsiya").AddComponent<Volume>();
        volume.isGlobal = true; volume.priority = 100; volume.sharedProfile = profile;
        RenderSettings.ambientLight = new Color(.5f, .53f, .58f);
        RenderSettings.fog = true; RenderSettings.fogColor = new Color(.36f, .5f, .62f); RenderSettings.fogDensity = .002f;
        EditorSceneManager.SaveScene(scene, ScenePath);
        List<EditorBuildSettingsScene> entries = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(ScenePath, true) };
        foreach (EditorBuildSettingsScene entry in EditorBuildSettings.scenes)
            if (entry.path != ScenePath) entries.Add(entry);
        EditorBuildSettings.scenes = entries.ToArray();
        Debug.Log("O‘yin sahnasi yaratildi: " + ScenePath);
    }

    static void GroundAndCity()
    {
        Cube("Shahar yer maydoni", new Vector3(0, -.6f, 80), new Vector3(500, 1, 340), wall);
        Cube("Asosiy asfalt yo‘l", new Vector3(0, -.08f, 35), new Vector3(16, .18f, 150), road);
        for (int z = -30; z < 73; z += 16)
            CityModel("Assets/Models/City/Roads/road-straight.glb", "Tayyor yo‘l bo‘lagi",
                new Vector3(0, .02f, z), 16);
        Cube("Chap piyodalar yo‘lagi", new Vector3(-11, .07f, 35), new Vector3(6, .24f, 150), concrete);
        Cube("O‘ng piyodalar yo‘lagi", new Vector3(11, .07f, 35), new Vector3(6, .24f, 150), concrete);
        for (int z = -30; z < 68; z += 8)
        {
            Cube("Yo‘l chizig‘i", new Vector3(0, .03f, z), new Vector3(.18f, .02f, 4), white);
            StreetLamp(-13, z); StreetLamp(13, z);
        }
        for (int side = -1; side <= 1; side += 2)
        for (int i = 0; i < 7; i++)
        {
            float z = -27 + i * 14;
            float x = side * 20;
            string modelName = i == 0 || i == 6 ? "building-sample-tower-a.glb" :
                "building-type-" + (char)('a' + i % 6) + ".glb";
            string buildingPath = "Assets/Models/City/Buildings/" +
                (modelName.StartsWith("building-sample") ? "Modular/" : "") + modelName;
            GameObject building = CityModel(buildingPath,
                "GitHub shahar binosi", new Vector3(x, 0, z), 10);
            if (building != null)
            {
                Bounds bounds = BoundsOf(building);
                GameObject collision = Cube("Bino devori to‘qnashuvi", bounds.center, bounds.size, dark);
                collision.GetComponent<Renderer>().enabled = false;
            }
            CityModel("Assets/Models/City/Buildings/" + (i % 2 == 0 ? "tree-large.glb" : "tree-small.glb"),
                "Shahar daraxti", new Vector3(side * 14.8f, 0, z + 6.5f), 4);
        }
        Cube("Kosmodrom zanjir devori chap", new Vector3(-22, 2, 85), new Vector3(.5f, 4, 70), metal);
        Cube("Kosmodrom zanjir devori o‘ng", new Vector3(22, 2, 85), new Vector3(.5f, 4, 70), metal);
        Cube("Darvoza yon ustuni chap", new Vector3(-9, 3, 72), new Vector3(1, 6, 1), concrete);
        Cube("Darvoza yon ustuni o‘ng", new Vector3(9, 3, 72), new Vector3(1, 6, 1), concrete);
        Sign("KOSMODROM", new Vector3(0, 6, 72), 48);
    }

    static Transform[] StationAndTargets()
    {
        Cube("Boshqaruv stansiyasi poli", new Vector3(0, -.12f, 109), new Vector3(38, .25f, 58), concrete);
        Cube("Stansiya chap devori", new Vector3(-19, 3.5f, 109), new Vector3(.4f, 7, 58), wall);
        Cube("Stansiya o‘ng devori", new Vector3(19, 3.5f, 109), new Vector3(.4f, 7, 58), wall);
        Cube("Stansiya orqa devori", new Vector3(0, 3.5f, 138), new Vector3(38, 7, .4f), wall);
        Cube("Stansiya tomi", new Vector3(0, 7.1f, 109), new Vector3(38, .4f, 58), concrete);
        // Ochiq old tomoni va oraliq eshiklar o‘yinchining xonalarga kirishiga imkon beradi.
        Cube("Reaktor devori", new Vector3(-1, 3.2f, 98), new Vector3(.3f, 6.4f, 13), wall);
        Cube("Boshqaruv devori", new Vector3(1, 3.2f, 111), new Vector3(.3f, 6.4f, 12), wall);
        Transform[] targets = new Transform[5];
        targets[0] = Marker("Darvoza nazorati", new Vector3(2, 1, 68));
        targets[1] = Console("Asosiy reaktor pulti", new Vector3(-11, 1, 96), blue);
        targets[2] = Console("Bort kompyuteri", new Vector3(11, 1, 97), blue);
        targets[3] = Console("Yoqilg‘i nasosi", new Vector3(12, 1, 123), orange);
        targets[4] = Marker("Raketaga chiqish joyi", new Vector3(51, 1, 150));
        Cube("Reaktor korpusi", new Vector3(-11, 2, 109), new Vector3(4, 4, 4), metal);
        foreach (Vector3 position in new[] { new Vector3(-10, 5.8f, 93), new Vector3(10, 5.8f, 96),
            new Vector3(-10, 5.8f, 117), new Vector3(10, 5.8f, 122) })
        {
            Light roomLight = new GameObject("Stansiya yoritgichi").AddComponent<Light>();
            roomLight.transform.position = position;
            roomLight.type = LightType.Point; roomLight.range = 22; roomLight.intensity = 7000;
        }
        for (int i = 0; i < 4; i++)
            Cube("Kabel va quvur", new Vector3(-13 + i, 5.5f, 109), new Vector3(.15f, .15f, 20), orange);
        Sign("BOSHQARUV STANSIYASI", new Vector3(0, 5.5f, 80), 38);
        return targets;
    }

    static RocketController RocketAndPad(out GameObject rocketCamera)
    {
        Vector3 center = new Vector3(60, 0, 150);
        Cube("Beton start maydonchasi", center + new Vector3(0, -.5f, 0), new Vector3(42, 1, 42), concrete);
        Cube("Olov kanali tubi", center + new Vector3(0, -2.5f, 0), new Vector3(6, .5f, 18), dark);
        for (int i = -1; i <= 1; i += 2)
            Cube("Olov kanali devori", center + new Vector3(i * 3.2f, -1.2f, 0), new Vector3(.5f, 2.5f, 18), metal);
        for (int i = -2; i <= 2; i++)
            Cube("Himoya to‘sig‘i", center + new Vector3(i * 7, 1, -22), new Vector3(5, 2, .5f), concrete);
        for (int i = 0; i < 4; i++)
        {
            float x = i % 2 == 0 ? 33 : 87;
            float z = i < 2 ? 128 : 172;
            StreetLamp(x, z);
        }
        for (int x = -1; x <= 1; x += 2)
        for (int z = -1; z <= 1; z += 2)
            Cube("Uchish minorasi ustuni", center + new Vector3(-10 + x * 1.5f, 37, z * 1.5f),
                new Vector3(.4f, 74, .4f), metal);
        for (int y = 5; y < 74; y += 5)
            Cube("Minora qavati", center + new Vector3(-10, y, 0), new Vector3(4, .25f, 4), metal);
        GameObject arm = new GameObject("Ajraladigan metall ko‘prik");
        arm.transform.position = center + new Vector3(-10, 50, 0);
        Cube("Ko‘prik", center + new Vector3(-5, 50, 0), new Vector3(10, .4f, 2), metal).transform.SetParent(arm.transform, true);
        Cube("Yonilg‘i shlangi", center + new Vector3(-5, 50.5f, 0), new Vector3(10, .2f, .2f), orange).transform.SetParent(arm.transform, true);
        Cube("Boshqaruv bunkeri", center + new Vector3(30, 3, 20), new Vector3(12, 6, 9), concrete);
        Cube("Radar minorasi", center + new Vector3(-32, 10, 18), new Vector3(1, 20, 1), metal);
        GameObject radar = Cube("Aylanuvchi radar antennasi", center + new Vector3(-32, 21, 18), new Vector3(8, .2f, 3), white);
        radar.AddComponent<CosmodromeRadar>();

        GameObject rocketObject = new GameObject("SpaceX Falcon 9");
        rocketObject.transform.position = center;
        GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Rocket/spacex_falcon_9_block_4.5.glb");
        if (model == null) throw new System.InvalidOperationException("Falcon 9 GLB import qilinmagan. glTFast paketini tekshiring.");
        GameObject visual = Object.Instantiate(model, rocketObject.transform);
        visual.name = "Haqiqiy Falcon 9 modeli";
        Bounds bounds = BoundsOf(visual);
        if (bounds.size.z > bounds.size.y && bounds.size.z > bounds.size.x) visual.transform.localRotation = Quaternion.Euler(-90, 0, 0);
        else if (bounds.size.x > bounds.size.y) visual.transform.localRotation = Quaternion.Euler(0, 0, 90);
        bounds = BoundsOf(visual);
        visual.transform.localScale *= 70f / Mathf.Max(.01f, bounds.size.y);
        bounds = BoundsOf(visual);
        visual.transform.position += Vector3.up * (center.y + .4f - bounds.min.y);
        var capsule = rocketObject.AddComponent<CapsuleCollider>();
        capsule.center = new Vector3(0, 35, 0); capsule.height = 70; capsule.radius = 2.5f;
        Rigidbody body = rocketObject.AddComponent<Rigidbody>();
        body.interpolation = RigidbodyInterpolation.Interpolate;
        RocketController flight = rocketObject.AddComponent<RocketController>();
        flight.enabled = false; flight.requireStartKey = true;
        flight.cameraTargetHeight = 35; flight.cameraDistance = 95;
        flight.swingArm = arm.transform;
        rocketObject.AddComponent<RocketPilotInput>().rocket = flight;
        flight.engineFlame = Particles("Dvigatel olovi", rocketObject.transform, center, new Color(1, .32f, .03f), 180, 22);
        flight.engineSmoke = Particles("Qalin tutun", null, center, new Color(.45f, .47f, .49f), 75, 8);
        flight.engineSound = rocketObject.AddComponent<AudioSource>();

        rocketCamera = new GameObject("Parvoz kamerasi");
        Camera camera = rocketCamera.AddComponent<Camera>(); camera.tag = "Untagged";
        var flightData = rocketCamera.GetComponent<HDAdditionalCameraData>();
        if (flightData == null) flightData = rocketCamera.AddComponent<HDAdditionalCameraData>();
        flightData.clearColorMode = HDAdditionalCameraData.ClearColorMode.Color;
        camera.backgroundColor = new Color(.005f, .008f, .025f);
        rocketCamera.AddComponent<AudioListener>();
        camera.transform.position = center + new Vector3(40, 20, 80);
        flight.chaseCamera = camera;
        Canvas flightCanvas = UI(); flightCanvas.transform.SetParent(rocketCamera.transform, false);
        flight.telemetryText = Label(flightCanvas.transform, "Parvoz ma’lumoti", new Vector2(20, -20), new Vector2(900, 220), 30, TextAlignmentOptions.TopLeft);
        flight.countdownText = Label(flightCanvas.transform, "Orqaga sanash", new Vector2(600, -450), new Vector2(700, 100), 64, TextAlignmentOptions.Center);
        var orbit = rocketCamera.AddComponent<SpaceOrbitController>(); orbit.rocket = flight;
        GameObject earth = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        earth.name = "Kosmosdan ko‘rinadigan Yer";
        earth.transform.SetParent(rocketCamera.transform, false);
        earth.transform.localPosition = new Vector3(-1100, -950, 2600);
        earth.transform.localScale = Vector3.one * 1300;
        earth.GetComponent<Renderer>().sharedMaterial = blue;
        Object.DestroyImmediate(earth.GetComponent<Collider>());
        orbit.earth = earth.GetComponent<Renderer>(); orbit.earth.enabled = false;
        GameObject stars = new GameObject("Kosmos yulduzlari");
        stars.transform.SetParent(rocketCamera.transform, false);
        var random = new System.Random(41);
        for (int i = 0; i < 60; i++)
        {
            float x = (float)(random.NextDouble() * 2 - 1) * 1600;
            float y = (float)(random.NextDouble() * 2 - 1) * 900;
            float z = 1200 + (float)random.NextDouble() * 1500;
            Sphere("Yulduz", rocketCamera.transform.TransformPoint(new Vector3(x, y, z)),
                Vector3.one * (3 + (float)random.NextDouble() * 5), white, stars.transform);
        }
        stars.SetActive(false);
        orbit.stars = stars;
        GameObject backdrop = GameObject.CreatePrimitive(PrimitiveType.Cube);
        backdrop.name = "Kosmos qora foni";
        backdrop.transform.SetParent(rocketCamera.transform, false);
        backdrop.transform.localPosition = new Vector3(0, 0, 4900);
        backdrop.transform.localScale = new Vector3(10000, 10000, .1f);
        string blackSkyPath = MaterialFolder + "/Kosmos foni.mat";
        Material blackSky = AssetDatabase.LoadAssetAtPath<Material>(blackSkyPath);
        if (blackSky == null)
        {
            blackSky = new Material(Shader.Find("HDRP/Unlit"));
            AssetDatabase.CreateAsset(blackSky, blackSkyPath);
        }
        blackSky.SetColor("_UnlitColor", new Color(.001f, .002f, .007f));
        EditorUtility.SetDirty(blackSky);
        backdrop.GetComponent<Renderer>().sharedMaterial = blackSky;
        Object.DestroyImmediate(backdrop.GetComponent<Collider>());
        backdrop.SetActive(false);
        orbit.spaceBackdrop = backdrop;
        rocketCamera.SetActive(false);
        return flight;
    }

    static void NPCs(Transform player, Camera camera, Canvas canvas)
    {
        var voice = new GameObject("O‘zbekcha ovozli suhbat").AddComponent<VoiceNPCSystem>();
        voice.player = player; voice.playerCamera = camera;
        voice.subtitle = Label(canvas.transform, "Suhbat subtitri", new Vector2(350, -760), new Vector2(1200, 110), 30, TextAlignmentOptions.Center);
        voice.prompt = Label(canvas.transform, "Suhbat tugmasi", new Vector2(630, -840), new Vector2(700, 60), 28, TextAlignmentOptions.Center);
        string[] roles = { "Fuqaro", "Fuqaro", "Fuqaro", "Fuqaro", "Qo‘riqchi", "Qo‘riqchi", "Muhandis", "Muhandis", "Parvoz direktori", "Dispetcher" };
        GameObject humanModel = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/RealCity/human.glb");
        for (int i = 0; i < 10; i++)
        {
            Vector3 pos = i < 4 ? new Vector3(i % 2 == 0 ? -10 : 10, 0, 5 + i * 10) :
                new Vector3(i % 2 == 0 ? -8 : 8, 0, 78 + (i - 4) * 9);
            GameObject person = new GameObject(roles[i] + " " + (i + 1));
            person.transform.position = pos;
            CapsuleCollider collider = person.AddComponent<CapsuleCollider>(); collider.height = 1.8f; collider.center = new Vector3(0, .9f, 0);
            var agent = person.AddComponent<NavMeshAgent>(); agent.radius = .35f; agent.height = 1.8f; agent.baseOffset = 0;
            var ai = person.AddComponent<NPCPatrolAI>();
            ai.waypoints = new[] { Marker("Yurish nuqtasi", pos + new Vector3(-2, 0, -4)), Marker("Yurish nuqtasi", pos + new Vector3(2, 0, 4)) };
            var talk = person.AddComponent<VoiceNPC>(); talk.displayName = roles[i]; talk.role = roles[i];
            if (humanModel == null) throw new System.InvalidOperationException("CC0 odam modeli topilmadi.");
            GameObject visual = Object.Instantiate(humanModel, person.transform);
            visual.name = "3D odam modeli";
            Bounds humanBounds = BoundsOf(visual);
            visual.transform.localScale *= 1.75f / Mathf.Max(.01f, humanBounds.size.y);
            humanBounds = BoundsOf(visual);
            visual.transform.position += Vector3.up * (pos.y - humanBounds.min.y);
            foreach (Collider childCollider in visual.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(childCollider);
        }
    }

    static GameObject Player()
    {
        GameObject player = new GameObject("O‘yinchi");
        player.transform.position = new Vector3(0, 1.1f, -22);
        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 1.8f; controller.center = new Vector3(0, .9f, 0);
        GameObject eye = new GameObject("Ko‘z kamerasi"); eye.transform.SetParent(player.transform, false);
        eye.transform.localPosition = new Vector3(0, 1.55f, 0);
        Camera camera = eye.AddComponent<Camera>(); camera.tag = "MainCamera";
        var streetData = eye.GetComponent<HDAdditionalCameraData>();
        if (streetData == null) streetData = eye.AddComponent<HDAdditionalCameraData>();
        streetData.clearColorMode = HDAdditionalCameraData.ClearColorMode.Color;
        camera.backgroundColor = new Color(.34f, .53f, .72f);
        camera.nearClipPlane = .05f; camera.farClipPlane = 3500;
        eye.AddComponent<AudioListener>();
        var motion = player.AddComponent<StationPlayerController>(); motion.playerCamera = camera;
        return player;
    }

    static Canvas UI()
    {
        var obj = new GameObject("O‘zbekcha ekran", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = obj.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = obj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        return canvas;
    }

    static TMP_Text Label(Transform parent, string name, Vector2 offset, Vector2 size, int fontSize, TextAlignmentOptions alignment)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0, 1); rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = offset; rect.sizeDelta = size;
        TMP_Text text = obj.GetComponent<TMP_Text>(); text.font = font;
        text.fontSize = fontSize; text.color = Color.white; text.alignment = alignment;
        return text;
    }

    static void Sign(string value, Vector3 position, int size)
    {
        GameObject obj = new GameObject(value, typeof(TextMeshPro)); obj.transform.position = position;
        obj.transform.rotation = Quaternion.Euler(0, 180, 0);
        TMP_Text text = obj.GetComponent<TMP_Text>(); text.font = font; text.text = value;
        text.fontSize = size; text.alignment = TextAlignmentOptions.Center;
        obj.transform.localScale = Vector3.one * .025f;
    }

    static Transform Console(string name, Vector3 position, Material accent)
    {
        GameObject body = Cube(name, position, new Vector3(2.2f, 1.5f, 1.1f), metal);
        Cube("Yorug‘ ekran", position + new Vector3(0, .45f, -.57f), new Vector3(1.8f, .7f, .08f), accent).transform.SetParent(body.transform, true);
        return body.transform;
    }

    static Transform Marker(string name, Vector3 position)
    {
        GameObject obj = new GameObject(name); obj.transform.position = position; return obj.transform;
    }

    static void StreetLamp(float x, float z)
    {
        CityModel("Assets/Models/City/Roads/light-curved.glb", "GitHub ko‘cha chirog‘i",
            new Vector3(x, 0, z), 3);
        Light light = new GameObject("Ko‘cha yoritgichi").AddComponent<Light>();
        light.transform.position = new Vector3(x, 5.8f, z);
        light.type = LightType.Point; light.range = 15; light.intensity = 900;
        smallLights.Add(light);
    }

    static GameObject CityModel(string path, string name, Vector3 position, float width)
    {
        GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (asset == null) throw new System.InvalidOperationException("Shahar modeli import qilinmadi: " + path);
        GameObject instance = Object.Instantiate(asset);
        instance.name = name;
        instance.transform.position = position;
        Bounds bounds = BoundsOf(instance);
        instance.transform.localScale *= width / Mathf.Max(.01f, bounds.size.x);
        bounds = BoundsOf(instance);
        instance.transform.position += Vector3.up * (position.y - bounds.min.y);
        return instance;
    }

    static GameObject Cube(string name, Vector3 pos, Vector3 size, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name; obj.transform.position = pos; obj.transform.localScale = size;
        obj.GetComponent<Renderer>().sharedMaterial = material; return obj;
    }

    static GameObject Sphere(string name, Vector3 pos, Vector3 size, Material material, Transform parent = null)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        obj.name = name; obj.transform.position = pos; obj.transform.localScale = size;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        if (parent != null) obj.transform.SetParent(parent, true);
        Object.DestroyImmediate(obj.GetComponent<Collider>());
        return obj;
    }

    static void Capsule(string name, Vector3 pos, Vector3 size, Material material, Transform parent)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        obj.name = name; obj.transform.position = pos; obj.transform.localScale = size;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        obj.transform.SetParent(parent, true);
        Object.DestroyImmediate(obj.GetComponent<Collider>());
    }

    static ParticleSystem Particles(string name, Transform parent, Vector3 position, Color color, float rate, float speed)
    {
        GameObject obj = new GameObject(name); if (parent != null) obj.transform.SetParent(parent, false);
        obj.transform.position = position;
        ParticleSystem system = obj.AddComponent<ParticleSystem>();
        var main = system.main; main.playOnAwake = false; main.startColor = color;
        main.startLifetime = 2f; main.startSize = 3f; main.startSpeed = speed;
        var emission = system.emission; emission.rateOverTime = rate;
        system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        return system;
    }

    static Bounds BoundsOf(GameObject root)
    {
        Renderer[] renderers = root.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return new Bounds(root.transform.position, Vector3.one);
        Bounds bounds = renderers[0].bounds;
        foreach (Renderer item in renderers) bounds.Encapsulate(item.bounds);
        return bounds;
    }

    static Material Mat(string name, Color color)
    {
        string path = MaterialFolder + "/" + name + ".mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;
        Shader shader = Shader.Find("HDRP/Lit"); if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader); material.name = name;
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        else material.color = color;
        AssetDatabase.CreateAsset(material, path); return material;
    }

    static TMP_FontAsset FontAsset()
    {
        string path = "Assets/OrbitalFrontier/UzbekTMP.asset";
        TMP_FontAsset existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
        if (existing != null) return existing;
        Font source = AssetDatabase.LoadAssetAtPath<Font>("Assets/OrbitalFrontier/Resources/UzbekRoboto.ttf");
        if (source == null) throw new System.InvalidOperationException("UzbekRoboto.ttf shrift topilmadi.");
        TMP_FontAsset created = TMP_FontAsset.CreateFontAsset(source);
        if (created == null) throw new System.InvalidOperationException("O‘zbekcha shrift yaratilmagan.");
        AssetDatabase.CreateAsset(created, path);
        if (created.material != null) AssetDatabase.AddObjectToAsset(created.material, created);
        if (created.atlasTextures != null && created.atlasTextures.Length > 0 && created.atlasTextures[0] != null)
            AssetDatabase.AddObjectToAsset(created.atlasTextures[0], created);
        AssetDatabase.SaveAssets();
        return created;
    }
}
