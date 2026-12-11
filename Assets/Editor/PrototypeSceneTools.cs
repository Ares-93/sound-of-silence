using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class PrototypeSceneTools
{
    [MenuItem("Prototype/Scenes/Add Open Scene to Build List")]
    private static void RegisterOpenScene()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(scene.path))
        {
            EditorUtility.DisplayDialog("Save the scene", "Save the open scene in Assets first.", "OK");
            return;
        }

        var scenes = EditorBuildSettings.scenes.ToList();
        var entry = scenes.Find(item => item.path == scene.path);
        if (entry == null)
            scenes.Add(new EditorBuildSettingsScene(scene.path, true));
        else
            entry.enabled = true;
        EditorBuildSettings.scenes = scenes.ToArray();
        Debug.Log("Registered scene: " + scene.path);
    }
}
