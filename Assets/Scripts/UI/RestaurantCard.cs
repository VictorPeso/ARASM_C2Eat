using System;
using C2Eat.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace C2Eat.UI
{
    /// <summary>
    /// Bottom panel with the selected restaurant: name, a details line (cuisine, distance)
    /// and either "Enter" or "Coming soon".
    /// </summary>
    public sealed class RestaurantCard : MonoBehaviour
    {
        [SerializeField] private TMP_Text nameLabel;
        [FormerlySerializedAs("cuisineLabel")]
        [SerializeField] private TMP_Text detailsLabel;
        [SerializeField] private TMP_Text comingSoonLabel;
        [SerializeField] private Button enterButton;
        [SerializeField] private TMP_Text enterLabel;
        [SerializeField] private Button closeButton;

        private Action onClosed;

        private void Awake()
        {
            closeButton.onClick.AddListener(() =>
            {
                Hide();
                onClosed?.Invoke();
            });
        }

        /// <param name="onEnter">Called when "Enter" is pressed; only offered for restaurants with a menu.</param>
        /// <param name="onCloseButton">Called when the user closes the card with its close button.</param>
        public void Show(Restaurant restaurant, string details, Action onEnter, Action onCloseButton)
        {
            nameLabel.text = restaurant.Name;
            detailsLabel.text = details;
            comingSoonLabel.text = UiText.ComingSoon;
            enterLabel.text = UiText.Enter;
            onClosed = onCloseButton;

            enterButton.gameObject.SetActive(restaurant.HasMenu);
            comingSoonLabel.gameObject.SetActive(!restaurant.HasMenu);
            enterButton.interactable = true;
            enterButton.onClick.RemoveAllListeners();
            enterButton.onClick.AddListener(() =>
            {
                enterButton.interactable = false; // avoid loading the AR scene twice
                onEnter();
            });

            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        public bool IsOpen => gameObject.activeSelf;
    }
}
