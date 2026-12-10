using System.IO;
using C2Eat.Data;
using C2Eat.Services;
using UnityEditor;
using UnityEngine;

namespace C2Eat.Bootstrap.Editor
{
    /// <summary>
    /// Temporary Editor tools to assign uploaded GLB models to dishes until the in-app Owner mode exists.
    /// They write to the same local store the app reads, so changes show the next time a dish is selected.
    /// </summary>
    internal static class ModelDevTools
    {
        private const string AssignMenu = "C2Eat/Dev/Assign GLB to Selected Dish...";
        private const string ClearMenu = "C2Eat/Dev/Clear Uploaded Models";

        private static LocalModelStore Store =>
            new LocalModelStore(Path.Combine(Application.persistentDataPath, LocalModelStore.DefaultFolderName));

        [MenuItem(AssignMenu)]
        private static void AssignGlbToSelectedDish()
        {
            C2Eat.Domain.Dish dish = ((DishDefinition)Selection.activeObject).ToDomain();
            string path = EditorUtility.OpenFilePanel($"GLB model for {dish.Name}", "", "glb");
            if (string.IsNullOrEmpty(path))
                return;

            try
            {
                Store.SaveModel(dish.Id, path);
                Debug.Log($"[C2Eat] {Path.GetFileName(path)} assigned to {dish.Name}. Select the dish again in the AR menu to see it.");
            }
            catch (InvalidModelFileException exception)
            {
                EditorUtility.DisplayDialog("C2Eat", exception.Message, "OK");
            }
        }

        [MenuItem(AssignMenu, true)]
        private static bool CanAssign() => Selection.activeObject is DishDefinition;

        [MenuItem(ClearMenu)]
        private static void ClearUploadedModels()
        {
            string folder = Path.Combine(Application.persistentDataPath, LocalModelStore.DefaultFolderName);
            if (Directory.Exists(folder))
                Directory.Delete(folder, recursive: true);
            Debug.Log("[C2Eat] Uploaded models cleared; dishes show their placeholders again.");
        }
    }
}
