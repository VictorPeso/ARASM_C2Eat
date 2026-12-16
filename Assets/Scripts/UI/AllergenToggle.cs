using UnityEngine;
using UnityEngine.UI;

namespace C2Eat.UI
{
    /// <summary>
    /// Allergen badge that can be marked. Unmarked ones are dimmed and have no highlight behind them.
    /// </summary>
    [RequireComponent(typeof(Toggle))]
    public sealed class AllergenToggle : MonoBehaviour
    {
        [SerializeField] private AllergenBadge badge;
        [SerializeField] private CanvasGroup badgeGroup;
        [SerializeField] private float unmarkedAlpha = 0.4f;

        private Toggle toggle;

        private Toggle Toggle => toggle != null ? toggle : toggle = GetComponent<Toggle>();

        public bool IsMarked => Toggle.isOn;

        private void Awake() => Toggle.onValueChanged.AddListener(_ => Refresh());

        public void Show(Sprite icon, string allergenName, bool marked)
        {
            badge.Show(icon, allergenName);
            Toggle.SetIsOnWithoutNotify(marked);
            Refresh();
        }

        private void Refresh() => badgeGroup.alpha = IsMarked ? 1f : unmarkedAlpha;
    }
}
