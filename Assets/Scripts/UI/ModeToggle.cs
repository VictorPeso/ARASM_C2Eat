using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace C2Eat.UI
{
    /// <summary>
    /// Two-segment switch between Customer and Owner mode. Provisional: a real app would require owner sign-in.
    /// </summary>
    public sealed class ModeToggle : MonoBehaviour
    {
        [SerializeField] private Button customerButton;
        [SerializeField] private TMP_Text customerLabel;
        [SerializeField] private Button ownerButton;
        [SerializeField] private TMP_Text ownerLabel;

        [SerializeField] private Color selectedBackground = new Color32(0xF2, 0xA5, 0x41, 0xFF);
        [SerializeField] private Color selectedText = new Color32(0x1E, 0x1E, 0x24, 0xFF);
        [SerializeField] private Color normalBackground = new Color(0f, 0f, 0f, 0f);
        [SerializeField] private Color normalText = Color.white;

        private bool isOwner;
        private Action<bool> onChanged;

        /// <param name="onModeChanged">Called with true when Owner mode is chosen, false for Customer.</param>
        public void Show(bool ownerMode, Action<bool> onModeChanged)
        {
            customerLabel.text = UiText.Customer;
            ownerLabel.text = UiText.Owner;
            onChanged = onModeChanged;

            customerButton.onClick.RemoveAllListeners();
            customerButton.onClick.AddListener(() => Select(false));
            ownerButton.onClick.RemoveAllListeners();
            ownerButton.onClick.AddListener(() => Select(true));

            isOwner = ownerMode;
            Refresh();
        }

        private void Select(bool owner)
        {
            if (owner == isOwner)
                return;
            isOwner = owner;
            Refresh();
            onChanged?.Invoke(owner);
        }

        private void Refresh()
        {
            Paint(customerButton, customerLabel, !isOwner);
            Paint(ownerButton, ownerLabel, isOwner);
        }

        private void Paint(Button button, TMP_Text label, bool selected)
        {
            button.image.color = selected ? selectedBackground : normalBackground;
            label.color = selected ? selectedText : normalText;
        }
    }
}
