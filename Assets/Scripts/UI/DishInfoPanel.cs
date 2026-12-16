using C2Eat.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace C2Eat.UI
{
    /// <summary>
    /// Bottom panel with a dish's name, price, description and allergens.
    /// The AR view stays visible above it.
    /// </summary>
    public sealed class DishInfoPanel : MonoBehaviour
    {
        [SerializeField] private TMP_Text nameLabel;
        [SerializeField] private TMP_Text priceLabel;
        [SerializeField] private TMP_Text descriptionLabel;
        [SerializeField] private TMP_Text allergensTitleLabel;
        [SerializeField] private TMP_Text noAllergensLabel;
        [SerializeField] private RectTransform allergenContainer;
        [SerializeField] private AllergenBadge allergenBadgePrefab;
        [SerializeField] private AllergenIconSet allergenIcons;
        [SerializeField] private Button closeButton;
        [SerializeField] private TMP_Text closeLabel;

        public bool IsOpen => gameObject.activeSelf;

        private void Awake()
        {
            closeButton.onClick.AddListener(Hide);
        }

        public void Show(Dish dish)
        {
            gameObject.SetActive(true);

            nameLabel.text = dish.Name;
            priceLabel.text = UiText.FormatPrice(dish.Price);
            closeLabel.text = UiText.Close;
            allergensTitleLabel.text = UiText.Allergens;
            noAllergensLabel.text = UiText.NoAllergensDeclared;

            descriptionLabel.text = dish.Description;
            descriptionLabel.gameObject.SetActive(dish.Description.Length > 0);

            foreach (Transform child in allergenContainer)
                Destroy(child.gameObject);
            foreach (Allergen allergen in dish.Allergens)
                Instantiate(allergenBadgePrefab, allergenContainer)
                    .Show(allergenIcons.GetIcon(allergen), UiText.AllergenName(allergen));

            bool hasAllergens = dish.Allergens.Count > 0;
            allergenContainer.gameObject.SetActive(hasAllergens);
            noAllergensLabel.gameObject.SetActive(!hasAllergens);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
