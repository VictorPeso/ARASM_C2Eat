using UnityEngine.SceneManagement;

namespace C2Eat.Services
{
    /// <summary>
    /// Single place that knows the app's scene names.
    /// </summary>
    public sealed class SceneNavigator
    {
        public const string RestaurantSelectionScene = "RestaurantSelection";
        public const string ARMenuScene = "ARMenu";

        public void GoToRestaurantSelection() => SceneManager.LoadScene(RestaurantSelectionScene);

        public void GoToARMenu() => SceneManager.LoadScene(ARMenuScene);
    }
}
