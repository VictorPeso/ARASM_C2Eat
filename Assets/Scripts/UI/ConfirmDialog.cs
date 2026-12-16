using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace C2Eat.UI
{
    /// <summary>
    /// Asks before an action that cannot be undone. Covers the whole screen, so nothing else can be pressed meanwhile.
    /// </summary>
    public sealed class ConfirmDialog : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text messageLabel;
        [SerializeField] private Button cancelButton;
        [SerializeField] private TMP_Text cancelLabel;
        [SerializeField] private Button confirmButton;
        [SerializeField] private TMP_Text confirmLabel;

        private Action onConfirm;

        private void Awake()
        {
            cancelButton.onClick.AddListener(Hide);
            confirmButton.onClick.AddListener(Confirm);
        }

        public void Show(string title, string message, string confirmText, Action onConfirmed)
        {
            titleLabel.text = title;
            messageLabel.text = message;
            cancelLabel.text = UiText.Cancel;
            confirmLabel.text = confirmText;
            onConfirm = onConfirmed;
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        private void Confirm()
        {
            Hide();
            onConfirm?.Invoke();
        }
    }
}
