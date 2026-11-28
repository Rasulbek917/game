using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class RealCityBuilder
{
    const string ScenePath = "Assets/OrbitalFrontier/Scenes/CityToSpaceScene.unity";
    const string AssetRoot = "Assets/Models/RealCity/";
    const string MaterialRoot = "Assets/OrbitalFrontier/RealCityMaterials/";

    [MenuItem("Tools/Build Real City & Launch Game")]
    public static void BuildAndPlay()
    {
        FullGameBuilder.Build();
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath) throw new InvalidOperationException("Shahar sahnasi ochilmadi.");
        RemoveOldCity();
        BuildStreet();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("RealCityBuilder: shahar qurildi va sahna saqlandi.");
        if (!Application.isBatchMode) EditorApplication.isPlaying = true;
    }

    static void RemoveOldCity()
    {
        string[] names = { "GitHub shahar binosi", "Shahar daraxti", "Tayyor yo‘l bo‘lagi",
            "GitHub ko‘cha chirog‘i", "Ko‘cha yoritgichi", "Asosiy asfalt yo‘l",
            "Chap piyodalar yo‘lagi", "O‘ng piyodalar yo‘lagi", "Yo‘l chizig‘i",
            "Bino devori to‘qnashuvi" };
        foreach (GameObject obj in UnityEngine.Object.FindObjectsOfType<GameObject>())
            if (Array.IndexOf(names, obj.name) >= 0) UnityEngine.Object.DestroyImmediate(obj);
    }

    static void BuildStreet()
    {
        Material asphalt = Surface("Asfalt PBR", "Asphalt021", new Color(.45f, .45f, .45f), new Vector2(2, 12));
        Material brick = Surface("G‘isht PBR", "Bricks066", new Color(.7f, .7f, .7f), new Vector2(3, 4));
        Material concrete = Surface("Beton PBR", "Concrete012", new Color(.65f, .65f, .65f), new Vector2(2, 2));
        Material plaster = Solid("Suvoq", new Color(.68f, .65f, .57f), .78f);
        Material window = Solid("Deraza oynasi", new Color(.06f, .15f, .21f), .16f);
        Material frame = Solid("Deraza romi", new Color(.16f, .19f, .21f), .7f);
        Material leaves = Solid("Yashil barg", new Color(.12f, .31f, .1f), .12f);
        Material trunk = Solid("Daraxt tanasi", new Color(.2f, .13f, .08f), .9f);
        Material line = Solid("Yo‘l chizig‘i oq", new Color(.75f, .73f, .65f), .85f);

        Cube("PBR asfalt yo‘li", new Vector3(0, -.05f, 25), new Vector3(13, .12f, 120), asphalt);
        for (int side = -1; side <= 1; side += 2)
        {
            Cube("Beton trotuar", new Vector3(side * 9.2f, .08f, 25), new Vector3(5.3f, .24f, 120), concrete);
            Cube("Trotuar bordyuri", new Vector3(side * 6.65f, .12f, 25), new Vector3(.28f, .28f, 120), concrete);
            for (int i = 0; i < 6; i++)
            {
                float z = -25 + i * 17f;
                Building(side, z, i, brick, plaster, concrete, window, frame);
                Tree(new Vector3(side * 10.9f, .2f, z + 8.5f), trunk, leaves);
                Pole(new Vector3(side * 6.9f, .15f, z + 2f), concrete, frame);
            }
        }
        for (int z = -26; z < 76; z += 9)
            Cube("Uzlukli yo‘l chizig‘i", new Vector3(0, .018f, z), new Vector3(.16f, .018f, 4), line);
        for (int side = -1; side <= 1; side += 2)
        for (int i = 0; i < 5; i++)
        {
            Vector3 start = new Vector3(side * 6.9f, 6.5f, -23 + i * 17);
            Vector3 end = start + Vector3.forward * 17;
            for (int wire = 0; wire < 3; wire++)
            {
                var cable = new GameObject("Osma elektr simi").AddComponent<LineRenderer>();
                cable.positionCount = 9;
                cable.sharedMaterial = frame;
                cable.widthMultiplier = .035f;
                cable.shadowCastingMode = ShadowCastingMode.Off;
                for (int j = 0; j < 9; j++)
                {
                    float t = j / 8f;
                    cable.SetPosition(j, Vector3.Lerp(start, end, t) +
                        new Vector3(side * wire * .12f, -(.45f + wire * .08f) * 4f * t * (1f - t), 0));
                }
            }
        }
    }

    static void Building(int side, float z, int index, Material brick, Material plaster,
        Material concrete, Material window, Material frame)
    {
        float x = side * 17.8f;
        float height = index % 3 == 0 ? 18f : 15f;
        Material facade = index % 3 == 0 ? plaster : brick;
        Cube("Ko‘p qavatli bino", new Vector3(x, height / 2, z), new Vector3(10, height, 13), facade);
        Cube("Bino poydevori", new Vector3(x, .5f, z), new Vector3(10.2f, 1, 13.2f), concrete);
        Cube("Bino tomi", new Vector3(x, height + .22f, z), new Vector3(10.5f, .45f, 13.5f), concrete);
        float front = x - side * 5.04f;
        for (int floor = 1; floor <= (height > 16 ? 5 : 4); floor++)
        for (int bay = -1; bay <= 1; bay++)
        {
            float wz = z + bay * 3.3f;
            float wy = 1.3f + floor * 2.85f;
            Cube("Deraza romi", new Vector3(front - side * .03f, wy, wz), new Vector3(.15f, 1.95f, 1.55f), frame);
            Cube("Deraza oynasi", new Vector3(front - side * .13f, wy, wz), new Vector3(.08f, 1.7f, 1.3f), window);
            Cube("Deraza tokchasi", new Vector3(front - side * .2f, wy - 1f, wz), new Vector3(.28f, .12f, 1.7f), concrete);
        }
        Cube("Kirish eshigi", new Vector3(front - side * .12f, 1.4f, z), new Vector3(.1f, 2.35f, 1.65f), frame);
        Cube("Eshik soyaboni", new Vector3(front - side * .8f, 2.75f, z), new Vector3(1.7f, .16f, 2.8f), concrete);
        if (index % 2 == 0)
            for (int floor = 2; floor <= 3; floor++)
                Cube("Balkon", new Vector3(front - side * .65f, 1.3f + floor * 2.85f - 1f, z + 3.3f),
                    new Vector3(1.35f, .14f, 2.2f), concrete);
    }

    static void Pole(Vector3 p, Material concrete, Material dark)
    {
        Cube("Beton simyog‘och", p + Vector3.up * 3.3f, new Vector3(.22f, 6.6f, .22f), concrete);
        Cube("Simyog‘och traversi", p + Vector3.up * 6.45f, new Vector3(1.05f, .12f, .12f), dark);
    }

    static void Tree(Vector3 p, Material trunk, Material leaves)
    {
        Cube("Daraxt tanasi", p + Vector3.up * 2.4f, new Vector3(.36f, 4.8f, .36f), trunk);
        for (int layer = 0; layer < 3; layer++)
            for (int branch = 0; branch < 4; branch++)
            {
                float angle = branch * Mathf.PI * .5f + layer * .3f;
                Vector3 center = p + new Vector3(Mathf.Cos(angle) * 1.1f, 4.2f + layer * .75f,
                    Mathf.Sin(angle) * 1.1f);
                GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown.name = "Yashil daraxt shoxi";
                crown.transform.position = center;
                crown.transform.localScale = new Vector3(2.9f, 2.1f, 2.9f);
                crown.GetComponent<Renderer>().sharedMaterial = leaves;
                UnityEngine.Object.DestroyImmediate(crown.GetComponent<Collider>());
            }
    }

    static GameObject Cube(string name, Vector3 position, Vector3 size, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.position = position;
        obj.transform.localScale = size;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        return obj;
    }

    static Material Surface(string name, string prefix, Color tint, Vector2 tiling)
    {
        Material mat = Solid(name, tint, .9f);
        string folder = AssetRoot + "Textures/";
        Texture2D color = AssetDatabase.LoadAssetAtPath<Texture2D>(folder + prefix + "_Color.jpg");
        TextureImporter importer = AssetImporter.GetAtPath(folder + prefix + "_NormalGL.jpg") as TextureImporter;
        if (importer != null && importer.textureType != TextureImporterType.NormalMap)
        {
            importer.textureType = TextureImporterType.NormalMap;
            importer.SaveAndReimport();
        }
        Texture2D normal = AssetDatabase.LoadAssetAtPath<Texture2D>(folder + prefix + "_NormalGL.jpg");
        if (color == null || normal == null) throw new FileNotFoundException("PBR tekstura topilmadi: " + prefix);
        mat.SetTexture("_BaseColorMap", color);
        mat.SetTextureScale("_BaseColorMap", tiling);
        mat.SetTexture("_NormalMap", normal);
        mat.SetTextureScale("_NormalMap", tiling);
        mat.SetFloat("_NormalScale", .7f);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Material Solid(string name, Color tint, float smoothness)
    {
        if (!AssetDatabase.IsValidFolder(MaterialRoot.TrimEnd('/')))
            AssetDatabase.CreateFolder("Assets/OrbitalFrontier", "RealCityMaterials");
        string path = MaterialRoot + name + ".mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("HDRP/Lit"));
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.SetColor("_BaseColor", tint);
        mat.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(mat);
        return mat;
    }

}
