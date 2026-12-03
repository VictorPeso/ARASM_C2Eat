using UnityEditor;
using UnityEditor.SceneManagement;

namespace C2Eat.Bootstrap.Editor
{
    /// <summary>
    /// Makes Play Mode always start from the Boot scene, so the app services exist
    /// whichever scene is open in the Editor. When Play Mode ends, the open scene is restored.
    /// </summary>
    [InitializeOnLoad]
    internal static class PlayModeStartScene
    {
        private const string BootScenePath = "Assets/Scenes/Boot.unity";

        static PlayModeStartScene()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.ExitingEditMode)
                EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(BootScenePath);
        }
    }
}
