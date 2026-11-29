using UnityEngine;
using UnityEngine.EventSystems;

namespace DriftGame.Frontend
{
    [DisallowMultipleComponent]
    public sealed class GarageInspectDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private Transform carAnchor;
        [SerializeField, Min(1f)] private float degreesPerScreenWidth = 220f;

        private Quaternion parkedRotation;
        private float yaw;
        private int? activePointer;
        private bool hasParkedRotation;

        private void OnEnable()
        {
            if (carAnchor == null)
            {
                Debug.LogError("GarageInspectDrag için Car Anchor alanını bağla.", this);
                return;
            }

            parkedRotation = carAnchor.localRotation;
            hasParkedRotation = true;
            yaw = 0f;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (hasParkedRotation && !activePointer.HasValue && eventData.button == PointerEventData.InputButton.Left)
                activePointer = eventData.pointerId;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (activePointer != eventData.pointerId)
                return;

            yaw = Mathf.Repeat(yaw - eventData.delta.x * degreesPerScreenWidth / Mathf.Max(1, Screen.width), 360f);
            carAnchor.localRotation = Quaternion.AngleAxis(yaw, Vector3.up) * parkedRotation;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (activePointer == eventData.pointerId)
                activePointer = null;
        }

        private void OnDisable()
        {
            if (hasParkedRotation && carAnchor != null)
                carAnchor.localRotation = parkedRotation;

            activePointer = null;
            hasParkedRotation = false;
        }
    }
}
