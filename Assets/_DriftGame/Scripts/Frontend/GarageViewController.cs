using System.Collections;
using UnityEngine;

namespace DriftGame.Frontend
{
    public sealed class GarageViewController : MonoBehaviour
    {
        [SerializeField] private Transform garageCamera;
        [SerializeField] private Transform homeView;
        [SerializeField] private Transform collectionView;
        [SerializeField] private GameObject homeMenu;
        [SerializeField] private GameObject collectionMenu;
        [SerializeField, Min(0.05f)] private float transitionSeconds = 0.35f;

        private bool inCollection;
        private bool transitioning;

        private void Start()
        {
            garageCamera.SetPositionAndRotation(homeView.position, homeView.rotation);
            homeMenu.SetActive(true);
            collectionMenu.SetActive(false);
        }

        public void OpenCollection()
        {
            if (!transitioning && !inCollection)
                StartCoroutine(ChangeView(true));
        }

        public void ReturnHome()
        {
            if (!transitioning && inCollection)
                StartCoroutine(ChangeView(false));
        }

        private IEnumerator ChangeView(bool openCollection)
        {
            transitioning = true;
            homeMenu.SetActive(false);
            collectionMenu.SetActive(false);

            Transform destination = openCollection ? collectionView : homeView;
            Vector3 startPosition = garageCamera.position;
            Quaternion startRotation = garageCamera.rotation;
            float elapsed = 0f;

            while (elapsed < transitionSeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / transitionSeconds);

                garageCamera.SetPositionAndRotation(
                    Vector3.Lerp(startPosition, destination.position, t),
                    Quaternion.Slerp(startRotation, destination.rotation, t));

                yield return null;
            }

            garageCamera.SetPositionAndRotation(destination.position, destination.rotation);
            inCollection = openCollection;
            homeMenu.SetActive(!inCollection);
            collectionMenu.SetActive(inCollection);
            transitioning = false;
        }
    }
}