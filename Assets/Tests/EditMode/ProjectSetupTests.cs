using System.Linq;
using NUnit.Framework;
using UnityEditor;

namespace C2Eat.Tests.EditMode
{
    public class ProjectSetupTests
    {
        private static readonly string[] ExpectedScenes =
        {
            "Assets/Scenes/Boot.unity",
            "Assets/Scenes/RestaurantSelection.unity",
            "Assets/Scenes/ARMenu.unity"
        };

        [Test]
        public void BuildSettings_ContainScenesInExpectedOrder()
        {
            var enabledScenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();

            CollectionAssert.AreEqual(ExpectedScenes, enabledScenes);
        }
    }
}
