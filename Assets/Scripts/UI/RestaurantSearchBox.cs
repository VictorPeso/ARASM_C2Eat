using System;
using System.Collections.Generic;
using C2Eat.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace C2Eat.UI
{
    /// <summary>
    /// Search field with a drop-down list of matching restaurants, updated while typing.
    /// The search itself is supplied from outside; this component only displays the results.
    /// </summary>
    public sealed class RestaurantSearchBox : MonoBehaviour
    {
        [SerializeField] private TMP_InputField inputField;
        [SerializeField] private TMP_Text placeholderLabel;
        [SerializeField] private RectTransform resultsPanel;
        [SerializeField] private RectTransform resultsContainer;
        [SerializeField] private Button resultButtonPrefab;
        [SerializeField] private TMP_Text noResultsLabel;

        private Func<string, IReadOnlyList<Restaurant>> search;
        private Action<Restaurant> onPicked;

        public void Show(Func<string, IReadOnlyList<Restaurant>> searchFunction, Action<Restaurant> onRestaurantPicked)
        {
            search = searchFunction ?? throw new ArgumentNullException(nameof(searchFunction));
            onPicked = onRestaurantPicked;
            placeholderLabel.text = UiText.SearchRestaurants;
            noResultsLabel.text = UiText.NoRestaurantsFound;

            inputField.onValueChanged.RemoveAllListeners();
            inputField.onValueChanged.AddListener(RefreshResults);
            HideResults();
        }

        public void HideResults() => resultsPanel.gameObject.SetActive(false);

        private void RefreshResults(string query)
        {
            foreach (Transform child in resultsContainer)
                Destroy(child.gameObject);

            if (string.IsNullOrWhiteSpace(query))
            {
                HideResults();
                return;
            }

            IReadOnlyList<Restaurant> results = search(query);
            foreach (Restaurant restaurant in results)
            {
                Button button = Instantiate(resultButtonPrefab, resultsContainer);
                button.GetComponentInChildren<TMP_Text>().text = UiText.SearchResult(restaurant.Name, restaurant.Cuisine);
                button.onClick.AddListener(() => Pick(restaurant));
            }

            noResultsLabel.gameObject.SetActive(results.Count == 0);
            resultsPanel.gameObject.SetActive(true);
        }

        private void Pick(Restaurant restaurant)
        {
            inputField.SetTextWithoutNotify(restaurant.Name);
            inputField.DeactivateInputField();
            HideResults();
            onPicked?.Invoke(restaurant);
        }
    }
}
