using TMPro;
using UnityEngine;

namespace DriftGame.Frontend
{
    public enum VehicleStatus { Locked, Owned, Selected }

    [DisallowMultipleComponent]
    [RequireComponent(typeof(TMP_Text))]
    public sealed class VehicleStatusLabel : MonoBehaviour
    {
        [SerializeField] private UITheme theme;

        [Header("Texts")]
        [SerializeField] private string lockedText = "KİLİTLİ";
        [SerializeField] private string ownedText = "GARAJINDA";
        [SerializeField] private string selectedText = "GARAJINDA · SEÇİLİ";

        private TMP_Text label;

#if UNITY_EDITOR
        private void Reset() => theme = UITheme.FindInEditor();
#endif

        public void Show(VehicleStatus status)
        {
            if (label == null)
                label = GetComponent<TMP_Text>();

            switch (status)
            {
                case VehicleStatus.Selected:
                    label.text = selectedText;
                    SetColor(ThemeColorRole.Primary);
                    break;
                case VehicleStatus.Owned:
                    label.text = ownedText;
                    SetColor(ThemeColorRole.TextMain);
                    break;
                default:
                    label.text = lockedText;
                    SetColor(ThemeColorRole.Locked);
                    break;
            }
        }

        private void SetColor(ThemeColorRole role)
        {
            if (theme != null)
                label.color = theme.Get(role);
        }
    }
}