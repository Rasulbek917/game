using CustomGame;
using OrbitalFrontier;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class RealCityPlaySmokeTest
{
    const string RunningKey = "RealCityPlaySmokeRunning";
    static double playStart;

    static RealCityPlaySmokeTest()
    {
        EditorApplication.playModeStateChanged += OnStateChanged;
        EditorApplication.update += Check;
    }

    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/OrbitalFrontier/Scenes/CityToSpaceScene.unity");
        EditorPrefs.SetBool(RunningKey, true);
        Debug.Log("RealCityPlaySmokeTest: Play rejimi boshlanmoqda.");
        EditorApplication.isPlaying = true;
    }

    static void OnStateChanged(PlayModeStateChange state)
    {
        if (!EditorPrefs.GetBool(RunningKey, false)) return;
        if (state == PlayModeStateChange.EnteredPlayMode) playStart = EditorApplication.timeSinceStartup;
    }

    static void Check()
    {
        if (!EditorPrefs.GetBool(RunningKey, false) || !EditorApplication.isPlaying || playStart <= 0) return;
        if (EditorApplication.timeSinceStartup - playStart < 3) return;
        bool player = Object.FindObjectOfType<StationPlayerController>() != null;
        bool missions = Object.FindObjectOfType<CityMissionFlow>() != null;
        bool rocket = Object.FindObjectOfType<RocketController>(true) != null;
        var allNpcs = Object.FindObjectsOfType<VoiceNPC>(true);
        int npcCount = Object.FindObjectsOfType<VoiceNPC>().Length;
        bool npcs = npcCount == 10;
        var listeners = Object.FindObjectsOfType<AudioListener>();
        foreach (var npc in allNpcs) Debug.Log("NPC: " + npc.name + " active=" + npc.gameObject.activeInHierarchy);
        foreach (var listener in listeners) Debug.Log("Listener: " + listener.name);
        bool valid = player && missions && rocket && npcs;
        Debug.Log("RealCityPlaySmokeTest: player=" + player + ", missions=" + missions +
            ", rocket=" + rocket + ", NPC count=" + npcCount + "/" + allNpcs.Length + ", listeners=" + listeners.Length +
            ", success=" + valid);
        EditorPrefs.DeleteKey(RunningKey);
        EditorApplication.isPlaying = false;
        if (Application.isBatchMode) EditorApplication.delayCall += () => EditorApplication.Exit(valid ? 0 : 1);
    }
}
