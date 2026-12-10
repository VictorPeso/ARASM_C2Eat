using System;
using System.Collections.Generic;
using C2Eat.Domain;
using C2Eat.Services;
using TMPro;
using UnityEngine;

namespace C2Eat.UI
{
    /// <summary>
    /// Start screen: app name and a map with the restaurants.
    /// Only displays data and reports which restaurant marker was clicked.
    /// </summary>
    public sealed class RestaurantSelectionScreen : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text subtitleLabel;
        [SerializeField] private TMP_Text attributionLabel;
        [SerializeField] private MapView mapView;
        [Tooltip("Zoom level when the screen opens: 15 shows most of Castelldefels.")]
        [SerializeField] private float initialZoom = 15f;

        private bool locked;

        public void Show(IMapTileSource tileSource, IReadOnlyList<Restaurant> restaurants, GeoCoordinate initialCenter,
            Action<Restaurant> onRestaurantClicked)
        {
            titleLabel.text = UiText.AppTitle;
            subtitleLabel.text = UiText.AppSubtitle;
            attributionLabel.text = UiText.MapAttribution;

            mapView.Initialize(tileSource, initialCenter, initialZoom);
            mapView.ShowMarkers(restaurants, restaurant =>
            {
                if (!locked)
                    onRestaurantClicked(restaurant);
            });
        }

        /// <summary>Ignores further marker clicks, e.g. while the next scene loads.</summary>
        public void Lock() => locked = true;
    }
}
