using System.Collections.Generic;
using TMPro;
using UnityEngine;
using DriftGame.Data;

namespace DriftGame.Frontend
{
    [DisallowMultipleComponent]
    public sealed class GarageCollectionMenu : MonoBehaviour
    {
        private enum Filter { All, Owned, Locked }

        [Header("Scene references")]
        [SerializeField] private GarageVehicleCollection collection;
        [SerializeField] private GameObject collectionBackButton;

        [Header("Vehicle card")]
        [SerializeField] private GameObject vehicleCard;
        [SerializeField] private TMP_Text titleText;

        [SerializeField] private VehicleStatusLabel statusLabel;
        [SerializeField] private TMP_Text counterText;
        [SerializeField] private RectTransform speedFill;
        [SerializeField] private RectTransform accelerationFill;
        [SerializeField] private RectTransform gripFill;
        [SerializeField] private RectTransform brakingFill;

        [Header("Browse controls")]
        [SerializeField] private GameObject emptyMessage;
        [SerializeField] private TMP_Text filterLabel;
        [SerializeField] private TMP_Text sortLabel;
        [SerializeField] private GameObject previousButton;
        [SerializeField] private GameObject nextButton;
        [SerializeField] private GameObject selectButton;

        [Header("Inspection")]
        [SerializeField] private GameObject browseLayer;
        [SerializeField] private GameObject inspectLayer;

        private readonly List<int> visible = new List<int>();
        private Filter filter;
        private bool sortBySpeed;
        private bool ready;
        private int position;
        private int ShownIndex => visible.Count == 0 ? -1 : visible[position];

        private void OnEnable()
        {
            if (collection == null || collectionBackButton == null || vehicleCard == null
                || titleText == null || statusLabel == null || counterText == null
                || speedFill == null || accelerationFill == null || gripFill == null || brakingFill == null)
            {
                Debug.LogError("GarageCollectionMenu üzerindeki Scene References ve Vehicle Card alanlarını kontrol et.", this);
                return;
            }
            if (!collection.Initialize())
                return;

            filter = Filter.All;
            sortBySpeed = false;
            ready = true;
            CloseInspect();
            RebuildList(collection.SelectedIndex);
        }

        private void OnDisable()
        {
            ready = false;
            if (collection != null && collection.IsReady)
                collection.ShowPreview(collection.SelectedIndex);

            visible.Clear();
        }

        public void NextVehicle() => Move(1);
        public void PreviousVehicle() => Move(-1);

        private void Move(int step)
        {
            if (visible.Count <= 1)
                return;

            position = (position + step + visible.Count) % visible.Count;
            RefreshCard();
        }

        public void SelectShown()
        {
            if (ShownIndex < 0)
                return;

            collection.Select(ShownIndex);
            RefreshCard();
        }

        public void CycleFilter()
        {
            if (!ready)
                return;

            filter = filter == Filter.Locked ? Filter.All : (Filter)((int)filter + 1);
            RebuildList(ShownIndex);
        }

        public void ToggleSort()
        {
            if (!ready)
                return;

            sortBySpeed = !sortBySpeed;
            RebuildList(ShownIndex);
        }

        private void RebuildList(int preferredIndex)
        {
            visible.Clear();
            for (int i = 0; i < collection.Count; i++)
            {
                bool owned = collection.IsOwned(i);
                if (filter == Filter.All || (filter == Filter.Owned && owned) || (filter == Filter.Locked && !owned))
                    visible.Add(i);
            }

            visible.Sort(CompareVehicles);
            position = visible.IndexOf(preferredIndex);
            if (position < 0)
                position = Mathf.Max(0, visible.IndexOf(collection.SelectedIndex));

            if (filterLabel != null)
            {
                switch (filter)
                {
                    case Filter.Owned: filterLabel.text = "Filtre · Garajımda"; break;
                    case Filter.Locked: filterLabel.text = "Filtre · Kilitli"; break;
                    default: filterLabel.text = "Filtre · Tümü"; break;
                }
            }
            if (sortLabel != null)
                sortLabel.text = sortBySpeed ? "Sıra · Hız" : "Sıra · Numara";

            RefreshCard();
        }

        private int CompareVehicles(int left, int right)
        {
            VehicleDefinition a = collection.DefinitionAt(left);
            VehicleDefinition b = collection.DefinitionAt(right);
            if (sortBySpeed && a.Speed != b.Speed)
                return b.Speed.CompareTo(a.Speed);

            int byNumber = a.CatalogNumber.CompareTo(b.CatalogNumber);
            return byNumber != 0 ? byNumber : string.CompareOrdinal(a.VehicleId, b.VehicleId);
        }

        private void RefreshCard()
        {
            int index = ShownIndex;
            bool hasVehicle = index >= 0;
            vehicleCard.SetActive(hasVehicle);
            if (emptyMessage != null)
                emptyMessage.SetActive(!hasVehicle);
            if (previousButton != null)
                previousButton.SetActive(visible.Count > 1);
            if (nextButton != null)
                nextButton.SetActive(visible.Count > 1);

            counterText.text = hasVehicle ? $"{position + 1}/{visible.Count}" : "0/0";
            collection.ShowPreview(index);
            if (!hasVehicle)
                return;

            VehicleDefinition vehicle = collection.DefinitionAt(index);
            bool owned = collection.IsOwned(index);
            bool selected = index == collection.SelectedIndex;
            titleText.text = $"#{vehicle.CatalogNumber:000}  {vehicle.DisplayName}";
            statusLabel.Show(selected ? VehicleStatus.Selected : owned ? VehicleStatus.Owned : VehicleStatus.Locked);
            if (selectButton != null)
                selectButton.SetActive(owned && !selected);

            SetBar(speedFill, vehicle.Speed);
            SetBar(accelerationFill, vehicle.Acceleration);
            SetBar(gripFill, vehicle.Grip);
            SetBar(brakingFill, vehicle.Braking);
        }

        private static void SetBar(RectTransform fill, int rating)
        {
            Vector2 anchor = fill.anchorMax;
            anchor.x = Mathf.Clamp01(rating / 100f);
            fill.anchorMax = anchor;
        }

        public void OpenInspect()
        {
            if (ShownIndex < 0 || browseLayer == null || inspectLayer == null)
                return;

            collectionBackButton.SetActive(false);
            browseLayer.SetActive(false);
            inspectLayer.SetActive(true);
        }

        public void CloseInspect()
        {
            if (inspectLayer != null)
                inspectLayer.SetActive(false);
            if (browseLayer != null)
                browseLayer.SetActive(true);
            if (collectionBackButton != null)
                collectionBackButton.SetActive(true);
        }
    }
}
