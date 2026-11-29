using UnityEngine;

namespace DriftGame.Frontend
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private RectTransform target;
        private Rect previousArea;
        private Vector2Int previousSize;

        private void Awake()
        {
            target = GetComponent<RectTransform>();
        }

        private void OnEnable()
        {
            ApplySafeArea();
        }

        private void Update()
        {
            if (Screen.safeArea != previousArea ||
                Screen.width != previousSize.x ||
                Screen.height != previousSize.y)
            {
                ApplySafeArea();
            }
        }

        private void ApplySafeArea()
        {
            int width = Screen.width;
            int height = Screen.height;

            if (width <= 0 || height <= 0)
                return;

            Rect area = Screen.safeArea;

            target.anchorMin = new Vector2(
                area.xMin / width,
                area.yMin / height);

            target.anchorMax = new Vector2(
                area.xMax / width,
                area.yMax / height);

            target.offsetMin = Vector2.zero;
            target.offsetMax = Vector2.zero;

            previousArea = area;
            previousSize = new Vector2Int(width, height);
        }
    }
}