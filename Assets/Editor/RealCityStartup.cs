using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class RealCityStartup
{
    static RealCityStartup()
    {
        EditorApplication.delayCall += OpenGameScene;
    }

    static void OpenGameScene()
    {
        if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (!string.IsNullOrEmpty(SceneManager.GetActiveScene().path)) return;
        EditorSceneManager.OpenScene("Assets/OrbitalFrontier/Scenes/CityToSpaceScene.unity");
    }
}
