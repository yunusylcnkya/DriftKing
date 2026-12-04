using UnityEngine;

namespace DriftGame.Frontend
{
    [CreateAssetMenu(menuName = "Drift Game/UI Theme", fileName = "UITheme")]
    public sealed class UITheme : ScriptableObject
    {
        [Header("Colors")]
        [SerializeField] private Color primary = new Color(1f, 0.35f, 0.1f);
        [SerializeField] private Color surface = new Color(0.08f, 0.08f, 0.1f, 0.85f);
        [SerializeField] private Color textMain = Color.white;
        [SerializeField] private Color textMuted = new Color(1f, 1f, 1f, 0.6f);
        [SerializeField] private Color locked = new Color(0.5f, 0.5f, 0.55f);

        public Color Primary => primary;
        public Color Surface => surface;
        public Color TextMain => textMain;
        public Color TextMuted => textMuted;
        public Color Locked => locked;
    }
}