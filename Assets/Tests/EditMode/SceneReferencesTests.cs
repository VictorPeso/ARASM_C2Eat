using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace C2Eat.Tests.EditMode
{
    /// <summary>
    /// Every serialized object reference on a C2Eat component in the build scenes must be assigned.
    /// </summary>
    public class SceneReferencesTests
    {
        private static IEnumerable<string> BuildScenes()
        {
            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
                if (scene.enabled)
                    yield return scene.path;
        }

        [TestCaseSource(nameof(BuildScenes))]
        public void C2EatComponents_HaveNoMissingReferences(string scenePath)
        {
            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
            var missing = new List<string>();
            try
            {
                foreach (GameObject root in scene.GetRootGameObjects())
                foreach (MonoBehaviour component in root.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (component == null || component.GetType().Namespace?.StartsWith("C2Eat") != true)
                        continue;

                    SerializedProperty property = new SerializedObject(component).GetIterator();
                    while (property.NextVisible(true))
                    {
                        if (property.propertyType == SerializedPropertyType.ObjectReference
                            && property.name != "m_Script"
                            && property.objectReferenceValue == null)
                        {
                            missing.Add($"{component.gameObject.name}.{component.GetType().Name}.{property.propertyPath}");
                        }
                    }
                }
            }
            finally
            {
                if (SceneManager.sceneCount > 1)
                    EditorSceneManager.CloseScene(scene, true);
            }

            CollectionAssert.IsEmpty(missing, $"Missing references in {scenePath}");
        }
    }
}
