using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace C2Eat.UI
{
    /// <summary>
    /// A clickable restaurant pin with its name, placed on the map by <see cref="MapView"/>.
    /// </summary>
    public sealed class MapMarker : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image pin;
        [SerializeField] private TMP_Text label;

        private const float SelectedScale = 1.35f;

        public RectTransform RectTransform => (RectTransform)transform;

        public void Bind(string displayName, Color pinColor, Action onClicked)
        {
            label.text = displayName;
            pin.color = pinColor;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClicked());
        }

        public void SetSelected(bool selected)
        {
            transform.localScale = selected ? Vector3.one * SelectedScale : Vector3.one;
            if (selected)
                transform.SetAsLastSibling(); // drawn above the other markers
        }
    }
}
