using UnityEngine;

namespace DriftGame.Frontend
{
    public enum ThemeColorRole { Primary, Surface, TextMain, TextMuted, Locked }

    [CreateAssetMenu(menuName = "Drift Game/UI Theme", fileName = "UITheme")]
    public sealed class UITheme : ScriptableObject
    {
        [Header("Colors")]
        [SerializeField] private Color primary = new Color(1f, 0.35f, 0.1f);
        [SerializeField] private Color surface = new Color(0.08f, 0.08f, 0.1f, 0.85f);
        [SerializeField] private Color textMain = Color.white;
        [SerializeField] private Color textMuted = new Color(1f, 1f, 1f, 0.6f);
        [SerializeField] private Color locked = new Color(0.5f, 0.5f, 0.55f);

        public Color Get(ThemeColorRole role)
        {
            switch (role)
            {
                case ThemeColorRole.Primary: return primary;
                case ThemeColorRole.Surface: return surface;
                case ThemeColorRole.TextMain: return textMain;
                case ThemeColorRole.TextMuted: return textMuted;
                case ThemeColorRole.Locked: return locked;
                default: return Color.magenta; // eksik rol göze batsın
            }
        }
    }
}