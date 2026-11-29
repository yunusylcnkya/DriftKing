using UnityEngine;
using UnityEngine.EventSystems;

namespace DriftGame.Frontend
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class GarageSign : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private GarageViewController garageViews;
        [SerializeField] private GameObject homeMenu;
        [SerializeField] private GameObject modalLayer;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            if (!homeMenu.activeInHierarchy || modalLayer.activeInHierarchy)
                return;

            garageViews.OpenCollection();
        }
    }
}