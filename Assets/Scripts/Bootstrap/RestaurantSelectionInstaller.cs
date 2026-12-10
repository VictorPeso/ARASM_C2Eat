using System.Collections.Generic;
using C2Eat.Domain;
using C2Eat.Services;
using C2Eat.UI;
using UnityEngine;

namespace C2Eat.Bootstrap
{
    /// <summary>
    /// Connects the RestaurantSelection (map) scene's UI to the app services.
    /// </summary>
    public sealed class RestaurantSelectionInstaller : MonoBehaviour
    {
        [SerializeField] private RestaurantSelectionScreen screen;

        private ILocationProvider location;

        private void Start()
        {
            AppContext context = AppBootstrapper.Context;
            if (context == null)
            {
                Debug.LogError("[C2Eat] Services not found. Start Play Mode from the Boot scene.");
                return;
            }

            location = context.Location;
            IReadOnlyList<Restaurant> restaurants = context.MenuRepository.GetRestaurants();
            screen.Show(context.MapTiles, restaurants, InitialMapCenter(restaurants),
                location.HasLocation ? location.CurrentLocation : (GeoCoordinate?)null,
                query => RestaurantSearch.Find(restaurants, query), restaurant =>
            {
                context.RestaurantSelection.Select(restaurant);
                Debug.Log($"[C2Eat] Restaurant selected: {restaurant}");
                context.Navigator.GoToARMenu();
            });
            location.LocationChanged += screen.SetUserLocation;
        }

        private void OnDestroy()
        {
            if (location != null)
                location.LocationChanged -= screen.SetUserLocation;
        }

        /// <summary>The map opens on the first restaurant that can be entered.</summary>
        private static GeoCoordinate InitialMapCenter(IReadOnlyList<Restaurant> restaurants)
        {
            foreach (Restaurant restaurant in restaurants)
                if (restaurant.HasMenu)
                    return restaurant.Location;
            return restaurants.Count > 0 ? restaurants[0].Location : default;
        }
    }
}
