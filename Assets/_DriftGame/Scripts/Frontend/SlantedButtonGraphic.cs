using UnityEngine;
using UnityEngine.UI;

namespace DriftGame.Frontend
{
    [AddComponentMenu("UI/Slanted Button Graphic")]
    public sealed class SlantedButtonGraphic : MaskableGraphic
    {
        [SerializeField, Min(0f)] private float slant = 18f;

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();

            Rect rect = GetPixelAdjustedRect();
            float inset = Mathf.Clamp(slant, 0f, rect.width * 0.45f);
            Color32 tint = color;

            mesh.AddVert(new Vector3(rect.xMin, rect.yMin), tint, Vector2.zero);
            mesh.AddVert(new Vector3(rect.xMin + inset, rect.yMax), tint, Vector2.up);
            mesh.AddVert(new Vector3(rect.xMax, rect.yMax), tint, Vector2.one);
            mesh.AddVert(new Vector3(rect.xMax - inset, rect.yMin), tint, Vector2.right);

            mesh.AddTriangle(0, 1, 2);
            mesh.AddTriangle(2, 3, 0);
        }
    }
}