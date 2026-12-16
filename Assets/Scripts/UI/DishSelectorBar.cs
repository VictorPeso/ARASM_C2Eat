using System;
using System.Collections.Generic;
using C2Eat.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace C2Eat.UI
{
    /// <summary>
    /// Bottom bar with one button per dish (name and price), scrolling sideways when they do not fit.
    /// Highlights the selected dish.
    /// </summary>
    public sealed class DishSelectorBar : MonoBehaviour
    {
        [SerializeField] private ScrollRect scrollRect;
        [SerializeField] private RectTransform buttonContainer;
        [SerializeField] private Button dishButtonPrefab;

        [Tooltip("Space kept beside the selected button, so the next one peeks in.")]
        [SerializeField] private float edgeMargin = 60f;

        [SerializeField] private Color normalBackground = new Color(0f, 0f, 0f, 0.65f);
        [SerializeField] private Color normalText = Color.white;
        [SerializeField] private Color selectedBackground = new Color32(0xF2, 0xA5, 0x41, 0xFF);
        [SerializeField] private Color selectedText = new Color32(0x1E, 0x1E, 0x24, 0xFF);

        private readonly Dictionary<string, Button> buttonsByDishId = new Dictionary<string, Button>();

        public void Show(IReadOnlyList<Dish> dishes, Action<Dish> onDishSelected)
        {
            for (int i = buttonContainer.childCount - 1; i >= 0; i--)
            {
                Transform oldButton = buttonContainer.GetChild(i);
                oldButton.SetParent(null, false); // leaves the layout now; Destroy waits until the end of the frame
                Destroy(oldButton.gameObject);
            }

            buttonsByDishId.Clear();

            foreach (Dish dish in dishes)
            {
                Button button = Instantiate(dishButtonPrefab, buttonContainer);
                button.GetComponentInChildren<TMP_Text>().text = $"{dish.Name}\n{UiText.FormatPrice(dish.Price)}";
                button.onClick.AddListener(() => onDishSelected(dish));
                buttonsByDishId.Add(dish.Id, button);
            }

            SetSelected(null);
        }

        public void SetSelected(Dish selectedDish)
        {
            foreach (KeyValuePair<string, Button> pair in buttonsByDishId)
            {
                bool isSelected = pair.Key == selectedDish?.Id;
                pair.Value.image.color = isSelected ? selectedBackground : normalBackground;
                pair.Value.GetComponentInChildren<TMP_Text>().color = isSelected ? selectedText : normalText;
                if (isSelected)
                    ScrollIntoView((RectTransform)pair.Value.transform);
            }
        }

        private void ScrollIntoView(RectTransform button)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(buttonContainer);
            float viewWidth = scrollRect.viewport.rect.width;
            float hiddenWidth = buttonContainer.rect.width - viewWidth;
            if (hiddenWidth <= 0f)
                return;

            float left = button.localPosition.x + button.rect.xMin - buttonContainer.rect.xMin;
            float right = left + button.rect.width;
            float scroll = scrollRect.horizontalNormalizedPosition * hiddenWidth;
            scroll = Mathf.Min(Mathf.Max(scroll, right + edgeMargin - viewWidth), left - edgeMargin);
            scrollRect.StopMovement();
            scrollRect.horizontalNormalizedPosition = Mathf.Clamp01(scroll / hiddenWidth);
        }
    }
}
