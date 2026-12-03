using C2Eat.UI;
using UnityEngine;

namespace C2Eat.Bootstrap
{
    /// <summary>
    /// Connects the ARMenu scene's UI to the app services.
    /// </summary>
    public sealed class ARMenuInstaller : MonoBehaviour
    {
        [SerializeField] private ARMenuHud hud;

        private void Start()
        {
            AppContext context = AppBootstrapper.Context;
            if (context == null)
            {
                Debug.LogError("[C2Eat] Services not found. Start Play Mode from the Boot scene.");
                return;
            }

            if (context.RestaurantSelection.HasSelection)
                Debug.Log($"[C2Eat] AR menu opened for: {context.RestaurantSelection.SelectedRestaurant}");
            else
                Debug.LogWarning("[C2Eat] AR menu opened without a selected restaurant.");

            hud.Show(context.Navigator.GoToRestaurantSelection);
        }
    }
}
