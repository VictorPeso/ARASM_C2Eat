using TMPro;
using UnityEngine;

namespace C2Eat.UI
{
    /// <summary>
    /// Small pill with a hint for the user and an optional spinner. Hidden when there is nothing to say.
    /// </summary>
    public sealed class StatusBanner : MonoBehaviour
    {
        [SerializeField] private TMP_Text messageLabel;
        [SerializeField] private RectTransform spinner;
        [SerializeField] private float spinnerDegreesPerSecond = 270f;

        /// <param name="text">Null or empty hides the banner.</param>
        public void Show(string text, bool busy)
        {
            bool visible = !string.IsNullOrEmpty(text);
            gameObject.SetActive(visible);
            if (!visible)
                return;

            messageLabel.text = text;
            spinner.gameObject.SetActive(busy);
        }

        private void Update()
        {
            if (spinner.gameObject.activeSelf)
                spinner.Rotate(0f, 0f, spinnerDegreesPerSecond * Time.unscaledDeltaTime);
        }
    }
}
