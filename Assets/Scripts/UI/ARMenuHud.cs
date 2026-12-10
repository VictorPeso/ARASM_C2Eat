using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace C2Eat.UI
{
    /// <summary>
    /// Screen-space controls shown over the AR camera view: Back, Cart and Add to cart.
    /// Cart and Add to cart are customer controls and are hidden in Owner mode.
    /// </summary>
    public sealed class ARMenuHud : MonoBehaviour
    {
        [SerializeField] private Button backButton;
        [SerializeField] private TMP_Text backLabel;
        [SerializeField] private Button cartButton;
        [SerializeField] private TMP_Text cartLabel;
        [SerializeField] private Button addToCartButton;
        [SerializeField] private TMP_Text addToCartLabel;

        public void Show(Action onBack, Action onOpenCart, Action onAddToCart)
        {
            backLabel.text = UiText.Back;
            addToCartLabel.text = UiText.AddToCart;

            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(() =>
            {
                backButton.interactable = false; // avoid leaving the scene twice
                onBack();
            });

            cartButton.onClick.RemoveAllListeners();
            cartButton.onClick.AddListener(() => onOpenCart());

            addToCartButton.onClick.RemoveAllListeners();
            addToCartButton.onClick.AddListener(() => onAddToCart());
        }

        public void SetCartItemCount(int itemCount) => cartLabel.text = UiText.CartButton(itemCount);

        public void SetAddToCartEnabled(bool enabled) => addToCartButton.interactable = enabled;

        /// <summary>Owner mode hides the customer controls (cart and add to cart).</summary>
        public void SetOwnerMode(bool ownerMode)
        {
            cartButton.gameObject.SetActive(!ownerMode);
            addToCartButton.gameObject.SetActive(!ownerMode);
        }
    }
}
