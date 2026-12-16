using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace C2Eat.UI
{
    /// <summary>
    /// Owner controls for the selected dish: add and edit, model status, upload, restore placeholder and scale.
    /// Only displays state and reports button presses.
    /// </summary>
    public sealed class OwnerPanel : MonoBehaviour
    {
        [SerializeField] private TMP_Text statusLabel;
        [SerializeField] private Button addButton;
        [SerializeField] private TMP_Text addLabel;
        [SerializeField] private Button editButton;
        [SerializeField] private TMP_Text editLabel;
        [SerializeField] private Button uploadButton;
        [SerializeField] private TMP_Text uploadLabel;
        [SerializeField] private Button restoreButton;
        [SerializeField] private TMP_Text restoreLabel;
        [SerializeField] private GameObject scaleRow;
        [SerializeField] private TMP_Text scaleTitleLabel;
        [SerializeField] private Button scaleDownButton;
        [SerializeField] private TMP_Text scaleValueLabel;
        [SerializeField] private Button scaleUpButton;
        [SerializeField] private Button scaleResetButton;
        [SerializeField] private TMP_Text scaleResetLabel;

        /// <param name="onScaleStep">Called with -1 (smaller), +1 (larger) or 0 (reset).</param>
        public void Show(Action onAddDish, Action onEditDish, Action onUpload, Action onRestore, Action<int> onScaleStep)
        {
            addLabel.text = UiText.AddDish;
            editLabel.text = UiText.EditDish;
            uploadLabel.text = UiText.UploadModel;
            restoreLabel.text = UiText.RestorePlaceholder;
            scaleTitleLabel.text = UiText.Scale;
            scaleResetLabel.text = UiText.Reset;

            Bind(addButton, onAddDish);
            Bind(editButton, onEditDish);
            Bind(uploadButton, onUpload);
            Bind(restoreButton, onRestore);
            Bind(scaleDownButton, () => onScaleStep(-1));
            Bind(scaleUpButton, () => onScaleStep(+1));
            Bind(scaleResetButton, () => onScaleStep(0));
        }

        public void SetVisible(bool visible) => gameObject.SetActive(visible);

        public void ShowNoDishSelected()
        {
            statusLabel.text = UiText.SelectDishFirst;
            editButton.interactable = false;
            uploadButton.interactable = false;
            restoreButton.gameObject.SetActive(false);
            scaleRow.SetActive(false);
        }

        /// <param name="scalePercent">Ignored when <paramref name="hasUploadedModel"/> is false.</param>
        public void ShowDish(string dishName, bool hasUploadedModel, int scalePercent, bool uploadAvailable)
        {
            statusLabel.text = UiText.OwnerStatus(dishName, hasUploadedModel, uploadAvailable);
            editButton.interactable = true;
            uploadButton.interactable = uploadAvailable;
            restoreButton.gameObject.SetActive(hasUploadedModel);
            scaleRow.SetActive(hasUploadedModel);
            scaleValueLabel.text = UiText.Percent(scalePercent);
        }

        private static void Bind(Button button, Action action)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => action());
        }
    }
}
