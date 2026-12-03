using System.Collections;
using TMPro;
using UnityEngine;

namespace C2Eat.UI
{
    /// <summary>
    /// Short non-blocking message that fades out after a moment.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class ToastMessage : MonoBehaviour
    {
        [SerializeField] private TMP_Text messageLabel;
        [SerializeField] private float visibleSeconds = 1.2f;
        [SerializeField] private float fadeSeconds = 0.3f;

        private CanvasGroup canvasGroup;
        private Coroutine running;

        private void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
        }

        public void Show(string message)
        {
            messageLabel.text = message;
            if (running != null)
                StopCoroutine(running);
            running = StartCoroutine(ShowThenFade());
        }

        private IEnumerator ShowThenFade()
        {
            canvasGroup.alpha = 1f;
            yield return new WaitForSeconds(visibleSeconds);

            for (float t = 0f; t < fadeSeconds; t += Time.deltaTime)
            {
                canvasGroup.alpha = 1f - t / fadeSeconds;
                yield return null;
            }

            canvasGroup.alpha = 0f;
            running = null;
        }
    }
}
