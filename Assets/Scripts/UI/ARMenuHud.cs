using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace C2Eat.UI
{
    /// <summary>
    /// Screen-space controls shown over the AR camera view: Back, Cart, Info and Add to cart.
    /// All but Back are customer controls and are hidden in Owner mode.
    /// </summary>
    public sealed class ARMenuHud : MonoBehaviour
    {
        [SerializeField] private Button backButton;
        [SerializeField] private TMP_Text backLabel;
        [SerializeField] private Button cartButton;
        [SerializeField] private TMP_Text cartLabel;
        [SerializeField] private Button addToCartButton;
        [SerializeField] private TMP_Text addToCartLabel;
        [SerializeField] private Button infoButton;
        [SerializeField] private TMP_Text infoLabel;

        public void Show(Action onBack, Action onOpenCart, Action onAddToCart, Action onShowInfo)
        {
            backLabel.text = UiText.Back;
            addToCartLabel.text = UiText.AddToCart;
            infoLabel.text = UiText.Info;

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

            infoButton.onClick.RemoveAllListeners();
            infoButton.onClick.AddListener(() => onShowInfo());
        }

        public void SetCartItemCount(int itemCount) => cartLabel.text = UiText.CartButton(itemCount);

        /// <summary>Info and Add to cart need a selected dish.</summary>
        public void SetDishActionsEnabled(bool enabled)
        {
            addToCartButton.interactable = enabled;
            infoButton.interactable = enabled;
        }

        /// <summary>Owner mode hides the customer controls (cart, info and add to cart).</summary>
        public void SetOwnerMode(bool ownerMode)
        {
            cartButton.gameObject.SetActive(!ownerMode);
            addToCartButton.gameObject.SetActive(!ownerMode);
            infoButton.gameObject.SetActive(!ownerMode);
        }
    }
}
