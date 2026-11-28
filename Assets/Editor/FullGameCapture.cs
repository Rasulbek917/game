using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class FullGameCapture
{
    [MenuItem("Tools/Capture Five Game Views")]
    public static void Capture()
    {
        EditorSceneManager.OpenScene("Assets/OrbitalFrontier/Scenes/CityToSpaceScene.unity");
        Camera street = null, flight = null;
        foreach (Camera item in Object.FindObjectsOfType<Camera>(true))
        {
            if (item.name == "Ko‘z kamerasi") street = item;
            if (item.name == "Parvoz kamerasi") flight = item;
        }
        if (street == null || flight == null) throw new System.InvalidOperationException("Sahna kameralari topilmadi.");
        string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "../Screenshots"));
        Directory.CreateDirectory(folder);
        Take(street, new Vector3(0, 2, -13), new Vector3(2, 2, 34), folder, "01_kocha.png");
        Take(street, new Vector3(0, 2, 22), new Vector3(10, 1.3f, 34), folder, "02_odamlar.png");
        Take(street, new Vector3(0, 2, 82), new Vector3(11, 1.5f, 98), folder, "03_stansiya.png");
        Take(street, new Vector3(25, 13, 115), new Vector3(60, 32, 150), folder, "04_kosmodrom.png");
        flight.gameObject.SetActive(true);
        Transform rocket = GameObject.Find("SpaceX Falcon 9").transform;
        rocket.position = new Vector3(60, 100000, 150);
        var orbit = flight.GetComponent<CustomGame.SpaceOrbitController>();
        orbit.earth.enabled = true;
        orbit.stars.SetActive(true);
        orbit.spaceBackdrop.SetActive(true);
        foreach (var volume in Object.FindObjectsOfType<UnityEngine.Rendering.Volume>())
            volume.enabled = false;
        flight.farClipPlane = 10000;
        flight.clearFlags = CameraClearFlags.SolidColor;
        flight.backgroundColor = new Color(.005f, .008f, .025f);
        Take(flight, new Vector3(120, 100035, 290), new Vector3(60, 100035, 150), folder, "05_kosmos.png");
        Debug.Log("5 ta sahna kadri saqlandi: " + folder);
    }

    static void Take(Camera camera, Vector3 position, Vector3 target, string folder, string name)
    {
        camera.transform.position = position;
        camera.transform.LookAt(target);
        RenderTexture texture = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32);
        camera.targetTexture = texture;
        camera.Render();
        RenderTexture.active = texture;
        Texture2D image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
        image.Apply();
        byte[] png = image.EncodeToPNG();
        File.WriteAllBytes(Path.Combine(folder, name), png);
        camera.targetTexture = null;
        RenderTexture.active = null;
        Object.DestroyImmediate(image);
        Object.DestroyImmediate(texture);
    }
}
