using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using C2Eat.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace C2Eat.UI
{
    /// <summary>
    /// Full-screen form to add or edit a dish. Reports only valid details; otherwise it shows what is wrong.
    /// </summary>
    public sealed class DishForm : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text nameTitleLabel;
        [SerializeField] private TMP_InputField nameField;
        [SerializeField] private TMP_Text categoryTitleLabel;
        [Tooltip("One button per dish category, in the order of the enum.")]
        [SerializeField] private Button[] categoryButtons;
        [SerializeField] private TMP_Text priceTitleLabel;
        [SerializeField] private TMP_InputField priceField;
        [SerializeField] private TMP_Text descriptionTitleLabel;
        [SerializeField] private TMP_InputField descriptionField;
        [SerializeField] private TMP_Text allergensTitleLabel;
        [SerializeField] private RectTransform allergenContainer;
        [SerializeField] private AllergenToggle allergenTogglePrefab;
        [SerializeField] private AllergenIconSet allergenIcons;
        [SerializeField] private TMP_Text errorLabel;
        [SerializeField] private Button cancelButton;
        [SerializeField] private TMP_Text cancelLabel;
        [SerializeField] private Button saveButton;
        [SerializeField] private TMP_Text saveLabel;

        [SerializeField] private Color selectedBackground = new Color32(0xF2, 0xA5, 0x41, 0xFF);
        [SerializeField] private Color selectedText = new Color32(0x1E, 0x1E, 0x24, 0xFF);
        [SerializeField] private Color normalBackground = new Color32(0x2A, 0x2A, 0x30, 0xFF);
        [SerializeField] private Color normalText = Color.white;

        private readonly Dictionary<Allergen, AllergenToggle> allergenToggles = new Dictionary<Allergen, AllergenToggle>();
        private DishCategory category;
        private Action<DishDetails> onSave;

        private void Awake()
        {
            nameField.characterLimit = DishDetails.MaxNameLength;
            descriptionField.characterLimit = DishDetails.MaxDescriptionLength;
            descriptionField.onValueChanged.AddListener(_ => RefreshDescriptionTitle());
            cancelButton.onClick.AddListener(Hide);
            saveButton.onClick.AddListener(Save);
            for (int i = 0; i < categoryButtons.Length; i++)
            {
                var buttonCategory = (DishCategory)i;
                categoryButtons[i].onClick.AddListener(() => SelectCategory(buttonCategory));
            }
        }

        /// <param name="dish">The dish to edit, or null to add a new one.</param>
        /// <param name="onSaveDetails">Called with valid details. The form stays open until <see cref="Hide"/>.</param>
        public void Show(Dish dish, Action<DishDetails> onSaveDetails)
        {
            onSave = onSaveDetails;
            gameObject.SetActive(true);
            SetFixedTexts(dish == null ? UiText.AddDish : UiText.EditDish);

            nameField.text = dish?.Name ?? string.Empty;
            priceField.text = dish?.Price.ToString("0.00", CultureInfo.InvariantCulture) ?? string.Empty;
            descriptionField.text = dish?.Description ?? string.Empty;
            SelectCategory(dish?.Category ?? DishCategory.Starter);
            ShowAllergens(dish?.Allergens ?? Array.Empty<Allergen>());
            ShowError(null);
        }

        public void Hide() => gameObject.SetActive(false);

        /// <param name="message">Null for none.</param>
        public void ShowError(string message) => errorLabel.text = message ?? string.Empty;

        private void SetFixedTexts(string title)
        {
            titleLabel.text = title;
            nameTitleLabel.text = UiText.DishName;
            categoryTitleLabel.text = UiText.Category;
            priceTitleLabel.text = UiText.PriceInEuros;
            allergensTitleLabel.text = UiText.AllergensToMark;
            cancelLabel.text = UiText.Cancel;
            saveLabel.text = UiText.Save;
            for (int i = 0; i < categoryButtons.Length; i++)
                categoryButtons[i].GetComponentInChildren<TMP_Text>().text = UiText.CategoryName((DishCategory)i);
            RefreshDescriptionTitle();
        }

        private void RefreshDescriptionTitle() =>
            descriptionTitleLabel.text = UiText.DescriptionWithCount(descriptionField.text.Length, DishDetails.MaxDescriptionLength);

        private void SelectCategory(DishCategory newCategory)
        {
            category = newCategory;
            for (int i = 0; i < categoryButtons.Length; i++)
            {
                bool isSelected = i == (int)category;
                categoryButtons[i].image.color = isSelected ? selectedBackground : normalBackground;
                categoryButtons[i].GetComponentInChildren<TMP_Text>().color = isSelected ? selectedText : normalText;
            }
        }

        private void ShowAllergens(IReadOnlyList<Allergen> marked)
        {
            foreach (Allergen allergen in Enum.GetValues(typeof(Allergen)))
            {
                if (!allergenToggles.TryGetValue(allergen, out AllergenToggle allergenToggle))
                {
                    allergenToggle = Instantiate(allergenTogglePrefab, allergenContainer);
                    allergenToggles.Add(allergen, allergenToggle);
                }

                allergenToggle.Show(allergenIcons.GetIcon(allergen), UiText.AllergenName(allergen), marked.Contains(allergen));
            }
        }

        private void Save()
        {
            IEnumerable<Allergen> marked = allergenToggles.Where(pair => pair.Value.IsMarked).Select(pair => pair.Key);
            DishDetailsError error = DishDetails.TryCreate(nameField.text, category, priceField.text, descriptionField.text,
                marked, out DishDetails details);

            ShowError(error == DishDetailsError.None ? null : UiText.DishError(error));
            if (error == DishDetailsError.None)
                onSave?.Invoke(details);
        }
    }
}
