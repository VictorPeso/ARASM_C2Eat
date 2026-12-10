using System;
using System.Collections.Generic;
using C2Eat.Domain;
using C2Eat.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace C2Eat.UI
{
    /// <summary>
    /// Start screen: app name, search box and a map with the restaurants and the user's position.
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
        [SerializeField] private Button locateButton;

        [Tooltip("Zoom level when the screen opens without a user location: 15 shows most of Castelldefels.")]
        [SerializeField] private float initialZoom = 15f;
        [Tooltip("Zoom level used to show a restaurant picked from the search results.")]
        [SerializeField] private float searchResultZoom = 17f;
        [Tooltip("Free space around the user and the restaurant when the map opens showing both.")]
        [SerializeField] private float openingMargin = 160f;
        [Tooltip("Distance of the locate button from the bottom of the map, with the card closed and open.")]
        [SerializeField] private float locateButtonBottom = 40f;
        [SerializeField] private float locateButtonBottomWithCard = 370f;

        private Action<Restaurant> onEnter;
        private GeoCoordinate? userLocation;
        private Restaurant openRestaurant;

        /// <param name="mainLocation">Restaurant location the map opens on (together with the user, if known).</param>
        public void Show(IMapTileSource tileSource, IReadOnlyList<Restaurant> restaurants, GeoCoordinate mainLocation,
            GeoCoordinate? currentUserLocation, Func<string, IReadOnlyList<Restaurant>> search, Action<Restaurant> onEnterRestaurant)
        {
            onEnter = onEnterRestaurant;
            titleLabel.text = UiText.AppTitle;
            subtitleLabel.text = UiText.AppSubtitle;
            attributionLabel.text = UiText.MapAttribution;

            mapView.Initialize(tileSource, mainLocation, initialZoom);
            mapView.ShowMarkers(restaurants, OpenCard);
            mapView.BackgroundClicked -= CloseCard;
            mapView.BackgroundClicked += CloseCard;

            searchBox.Show(search, restaurant =>
            {
                mapView.FocusOn(restaurant.Location, searchResultZoom);
                OpenCard(restaurant);
            });

            locateButton.onClick.RemoveAllListeners();
            locateButton.onClick.AddListener(() =>
            {
                if (userLocation.HasValue)
                    mapView.CenterOn(userLocation.Value);
            });

            locateButton.gameObject.SetActive(false);
            if (currentUserLocation.HasValue)
            {
                SetUserLocation(currentUserLocation.Value);
                mapView.FitToShow(currentUserLocation.Value, mainLocation, openingMargin);
            }

            CloseCard();
        }

        public void SetUserLocation(GeoCoordinate location)
        {
            userLocation = location;
            mapView.SetUserLocation(location);
            locateButton.gameObject.SetActive(true);
            if (openRestaurant != null && card.IsOpen)
                OpenCard(openRestaurant); // refresh the distance
        }

        private void OpenCard(Restaurant restaurant)
        {
            openRestaurant = restaurant;
            searchBox.HideResults();
            mapView.SetSelectedMarker(restaurant);
            card.Show(restaurant, Details(restaurant), () => onEnter(restaurant), OnCardClosed);
            MoveLocateButton(locateButtonBottomWithCard);
        }

        private void CloseCard()
        {
            searchBox.HideResults();
            card.Hide();
            OnCardClosed();
        }

        private void OnCardClosed()
        {
            openRestaurant = null;
            mapView.SetSelectedMarker(null);
            MoveLocateButton(locateButtonBottom);
        }

        private string Details(Restaurant restaurant) =>
            userLocation.HasValue
                ? UiText.CuisineWithDistance(restaurant.Cuisine, GeoDistance.Meters(userLocation.Value, restaurant.Location))
                : restaurant.Cuisine;

        private void MoveLocateButton(float bottom)
        {
            var rect = (RectTransform)locateButton.transform;
            rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, bottom);
        }

        private void OnDestroy()
        {
            if (mapView != null)
                mapView.BackgroundClicked -= CloseCard;
        }
    }
}
