using TMPro;
using UnityEngine;

namespace DriftGame.Frontend
{
    // Yeni roller HER ZAMAN sona eklenir; sıra serileştirilmiş değerleri etkiler.
    public enum ThemeColorRole
    {
        Primary, Surface, TextMain, TextMuted, Locked,
        SurfaceRaised, TextOnPrimary
    }

    [CreateAssetMenu(menuName = "Drift Game/UI Theme", fileName = "UITheme")]
    public sealed class UITheme : ScriptableObject
    {
        [Header("Font")]
        [SerializeField] private TMP_FontAsset font;

        [Header("Colors")]
        [SerializeField] private Color primary = new Color(1f, 0.35f, 0.1f);
        [SerializeField] private Color surface = new Color(0.098f, 0.106f, 0.125f, 1f);
        [SerializeField] private Color surfaceRaised = new Color(0.157f, 0.173f, 0.196f, 1f);
        [SerializeField] private Color textMain = Color.white;
        [SerializeField] private Color textMuted = new Color(1f, 1f, 1f, 0.6f);
        [SerializeField] private Color textOnPrimary = new Color(0.1f, 0.1f, 0.1f, 1f);
        [SerializeField] private Color locked = new Color(0.5f, 0.5f, 0.55f);

        public TMP_FontAsset Font => font;

        public Color Get(ThemeColorRole role)
        {
            switch (role)
            {
                case ThemeColorRole.Primary: return primary;
                case ThemeColorRole.Surface: return surface;
                case ThemeColorRole.SurfaceRaised: return surfaceRaised;
                case ThemeColorRole.TextMain: return textMain;
                case ThemeColorRole.TextMuted: return textMuted;
                case ThemeColorRole.TextOnPrimary: return textOnPrimary;
                case ThemeColorRole.Locked: return locked;
                default: return Color.magenta; // eksik rol göze batsın
            }
        }

#if UNITY_EDITOR
        // Reset() sırasında bileşenlerin temayı otomatik bulması için.
        public static UITheme FindInEditor()
        {
            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:UITheme");
            if (guids.Length == 0)
                return null;

            string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guids[0]);
            return UnityEditor.AssetDatabase.LoadAssetAtPath<UITheme>(path);
        }
#endif
    }
}