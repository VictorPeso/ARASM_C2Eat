using System.Collections.Generic;
using System.Text;
using C2Eat.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace C2Eat.UI
{
    /// <summary>
    /// Modal panel listing the cart lines and the total. Read-only in the MVP.
    /// </summary>
    public sealed class CartPopup : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text linesLabel;
        [SerializeField] private TMP_Text totalLabel;
        [SerializeField] private Button closeButton;
        [SerializeField] private TMP_Text closeLabel;

        public bool IsOpen => gameObject.activeSelf;

        private void Awake()
        {
            closeButton.onClick.AddListener(Hide);
        }

        public void Show(IReadOnlyList<CartLine> lines, decimal total)
        {
            gameObject.SetActive(true);
            Refresh(lines, total);
        }

        public void Refresh(IReadOnlyList<CartLine> lines, decimal total)
        {
            titleLabel.text = UiText.YourOrder;
            closeLabel.text = UiText.Close;

            if (lines.Count == 0)
            {
                linesLabel.alignment = TextAlignmentOptions.Center;
                linesLabel.text = UiText.EmptyCart;
                totalLabel.gameObject.SetActive(false);
                return;
            }

            var text = new StringBuilder();
            foreach (CartLine line in lines)
                text.Append($"{line.Dish.Name} x{line.Quantity}<pos=72%>{UiText.FormatPrice(line.Subtotal)}\n");

            linesLabel.alignment = TextAlignmentOptions.TopLeft;
            linesLabel.text = text.ToString();
            totalLabel.gameObject.SetActive(true);
            totalLabel.text = $"{UiText.Total}<pos=72%>{UiText.FormatPrice(total)}";
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
