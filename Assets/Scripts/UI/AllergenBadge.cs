using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace C2Eat.UI
{
    /// <summary>
    /// Allergen icon with its name below.
    /// </summary>
    public sealed class AllergenBadge : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private TMP_Text nameLabel;

        public void Show(Sprite icon, string allergenName)
        {
            iconImage.sprite = icon;
            iconImage.enabled = icon != null; // the name alone is still correct without an icon
            nameLabel.text = allergenName;
        }
    }
}
