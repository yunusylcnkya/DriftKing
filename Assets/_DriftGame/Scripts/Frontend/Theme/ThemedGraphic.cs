using UnityEngine;
using UnityEngine.UI;

namespace DriftGame.Frontend
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Graphic))]
    public sealed class ThemedGraphic : MonoBehaviour
    {
        [SerializeField] private UITheme theme;
        [SerializeField] private ThemeColorRole role;

        private void OnEnable() => Apply();

#if UNITY_EDITOR
        private void OnValidate() => Apply(); // Inspector'da anlık önizleme
#endif

        private void Apply()
        {
            if (theme == null)
                return;

            GetComponent<Graphic>().color = theme.Get(role);
        }
    }
}