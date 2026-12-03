using System;
using System.Collections.Generic;
using C2Eat.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace C2Eat.UI
{
    /// <summary>
    /// Bottom bar with one button per dish (name and price). Highlights the selected dish.
    /// </summary>
    public sealed class DishSelectorBar : MonoBehaviour
    {
        [SerializeField] private RectTransform buttonContainer;
        [SerializeField] private Button dishButtonPrefab;

        [SerializeField] private Color normalBackground = new Color(0f, 0f, 0f, 0.65f);
        [SerializeField] private Color normalText = Color.white;
        [SerializeField] private Color selectedBackground = new Color32(0xF2, 0xA5, 0x41, 0xFF);
        [SerializeField] private Color selectedText = new Color32(0x1E, 0x1E, 0x24, 0xFF);

        private readonly Dictionary<Dish, Button> buttonsByDish = new Dictionary<Dish, Button>();

        public void Show(IReadOnlyList<Dish> dishes, Action<Dish> onDishSelected)
        {
            foreach (Transform child in buttonContainer)
                Destroy(child.gameObject);
            buttonsByDish.Clear();

            foreach (Dish dish in dishes)
            {
                Button button = Instantiate(dishButtonPrefab, buttonContainer);
                button.GetComponentInChildren<TMP_Text>().text = $"{dish.Name}\n{UiText.FormatPrice(dish.Price)}";
                button.onClick.AddListener(() => onDishSelected(dish));
                buttonsByDish.Add(dish, button);
            }

            SetSelected(null);
        }

        public void SetSelected(Dish selectedDish)
        {
            foreach (KeyValuePair<Dish, Button> pair in buttonsByDish)
            {
                bool isSelected = pair.Key == selectedDish;
                pair.Value.image.color = isSelected ? selectedBackground : normalBackground;
                pair.Value.GetComponentInChildren<TMP_Text>().color = isSelected ? selectedText : normalText;
            }
        }
    }
}
