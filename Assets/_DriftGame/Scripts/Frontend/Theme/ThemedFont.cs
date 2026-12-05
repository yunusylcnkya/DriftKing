using TMPro;
using UnityEngine;

namespace DriftGame.Frontend
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TMP_Text))]
    public sealed class ThemedFont : MonoBehaviour
    {
        [SerializeField] private UITheme theme;

        private void OnEnable() => Apply();

#if UNITY_EDITOR
        private void Reset() => theme = UITheme.FindInEditor();
        private void OnValidate() => Apply();
#endif

        private void Apply()
        {
            if (theme == null || theme.Font == null)
                return;

            TMP_Text text = GetComponent<TMP_Text>();
            if (text.font != theme.Font)
                text.font = theme.Font;
        }
    }
}