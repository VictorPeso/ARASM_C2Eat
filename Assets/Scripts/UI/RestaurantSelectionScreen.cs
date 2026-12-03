using System;
using System.Collections.Generic;
using C2Eat.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace C2Eat.UI
{
    /// <summary>
    /// Start screen: app name and one button per restaurant.
    /// Only displays data and reports the user's choice.
    /// </summary>
    public sealed class RestaurantSelectionScreen : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text subtitleLabel;
        [SerializeField] private TMP_Text promptLabel;
        [SerializeField] private RectTransform restaurantListContainer;
        [SerializeField] private Button restaurantButtonPrefab;

        private readonly List<Button> restaurantButtons = new List<Button>();

        public void Show(IReadOnlyList<Restaurant> restaurants, Action<Restaurant> onRestaurantSelected)
        {
            titleLabel.text = UiText.AppTitle;
            subtitleLabel.text = UiText.AppSubtitle;
            promptLabel.text = UiText.ChooseRestaurant;

            foreach (Transform child in restaurantListContainer)
                Destroy(child.gameObject);
            restaurantButtons.Clear();

            foreach (Restaurant restaurant in restaurants)
            {
                Button button = Instantiate(restaurantButtonPrefab, restaurantListContainer);
                button.GetComponentInChildren<TMP_Text>().text = restaurant.Name;
                button.onClick.AddListener(() =>
                {
                    SetButtonsInteractable(false); // avoid loading the AR scene twice
                    onRestaurantSelected(restaurant);
                });
                restaurantButtons.Add(button);
            }
        }

        private void SetButtonsInteractable(bool interactable)
        {
            foreach (Button button in restaurantButtons)
                button.interactable = interactable;
        }
    }
}
