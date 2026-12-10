using System;
using System.Collections.Generic;
using C2Eat.Domain;
using C2Eat.Services;
using TMPro;
using UnityEngine;

namespace C2Eat.UI
{
    /// <summary>
    /// Start screen: app name, search box and a map with the restaurants.
    /// Picking a restaurant (marker or search result) opens its card; the card reports when the user enters.
    /// </summary>
    public sealed class RestaurantSelectionScreen : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text subtitleLabel;
        [SerializeField] private TMP_Text attributionLabel;
        [SerializeField] private MapView mapView;
        [SerializeField] private RestaurantSearchBox searchBox;
        [SerializeField] private RestaurantCard card;
        [Tooltip("Zoom level when the screen opens: 15 shows most of Castelldefels.")]
        [SerializeField] private float initialZoom = 15f;
        [Tooltip("Zoom level used to show a restaurant picked from the search results.")]
        [SerializeField] private float searchResultZoom = 17f;

        private Action<Restaurant> onEnter;

        public void Show(IMapTileSource tileSource, IReadOnlyList<Restaurant> restaurants, GeoCoordinate initialCenter,
            Func<string, IReadOnlyList<Restaurant>> search, Action<Restaurant> onEnterRestaurant)
        {
            onEnter = onEnterRestaurant;
            titleLabel.text = UiText.AppTitle;
            subtitleLabel.text = UiText.AppSubtitle;
            attributionLabel.text = UiText.MapAttribution;

            mapView.Initialize(tileSource, initialCenter, initialZoom);
            mapView.ShowMarkers(restaurants, OpenCard);
            mapView.BackgroundClicked -= CloseCard;
            mapView.BackgroundClicked += CloseCard;

            searchBox.Show(search, restaurant =>
            {
                mapView.FocusOn(restaurant.Location, searchResultZoom);
                OpenCard(restaurant);
            });

            card.Hide();
        }

        private void OpenCard(Restaurant restaurant)
        {
            searchBox.HideResults();
            mapView.SetSelectedMarker(restaurant);
            card.Show(restaurant, () => onEnter(restaurant), () => mapView.SetSelectedMarker(null));
        }

        private void CloseCard()
        {
            searchBox.HideResults();
            mapView.SetSelectedMarker(null);
            card.Hide();
        }

        private void OnDestroy()
        {
            if (mapView != null)
                mapView.BackgroundClicked -= CloseCard;
        }
    }
}
