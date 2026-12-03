using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace C2Eat.UI
{
    /// <summary>
    /// Screen-space controls shown over the AR camera view.
    /// </summary>
    public sealed class ARMenuHud : MonoBehaviour
    {
        [SerializeField] private Button backButton;
        [SerializeField] private TMP_Text backLabel;

        public void Show(Action onBack)
        {
            backLabel.text = UiText.Back;
            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(() =>
            {
                backButton.interactable = false; // avoid leaving the scene twice
                onBack();
            });
        }
    }
}
