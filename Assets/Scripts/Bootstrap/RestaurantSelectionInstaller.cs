using C2Eat.UI;
using UnityEngine;

namespace C2Eat.Bootstrap
{
    /// <summary>
    /// Connects the RestaurantSelection scene's UI to the app services.
    /// </summary>
    public sealed class RestaurantSelectionInstaller : MonoBehaviour
    {
        [SerializeField] private RestaurantSelectionScreen screen;

        private void Start()
        {
            AppContext context = AppBootstrapper.Context;
            if (context == null)
            {
                Debug.LogError("[C2Eat] Services not found. Start Play Mode from the Boot scene.");
                return;
            }

            screen.Show(context.MenuRepository.GetRestaurants(), restaurant =>
            {
                context.RestaurantSelection.Select(restaurant);
                Debug.Log($"[C2Eat] Restaurant selected: {restaurant}");
                context.Navigator.GoToARMenu();
            });
        }
    }
}
