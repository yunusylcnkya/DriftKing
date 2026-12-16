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
        [SerializeField] private TMP_Text actionLabel;
        [SerializeField] private TMP_Text balanceLabel;
        [SerializeField] private TMP_Text kitLabel;
        [SerializeField] private GameObject kitButton;
        [SerializeField] private TMP_Text speedLabel;
        [SerializeField] private TMP_Text accelerationLabel;
        [SerializeField] private TMP_Text gripLabel;
        [SerializeField] private TMP_Text brakingLabel;
        private bool confirming;
        private int shownLevel;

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
                || kitButton == null || kitLabel == null || actionLabel == null || selectButton == null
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

            int index = ShownIndex;
            if (!collection.IsOwned(index))
            {
                if (!Confirm(collection.DefinitionAt(index).Price))
                    return;

                if (collection.TryBuy(index) && filter == Filter.Locked)
                    filter = Filter.Owned;
            }
            else if (shownLevel > collection.PurchasedLevel(index))
            {
                if (!Confirm(collection.DefinitionAt(index).UpgradePrice(shownLevel)))
                    return;
                collection.TryBuyUpgrade(index, shownLevel);
            }
            else if (shownLevel != collection.Level(index))
            {
                collection.TryEquip(index, shownLevel);
            }
            else if (index != collection.SelectedIndex)
            {
                collection.Select(index);
            }
            else if (collection.PurchasedLevel(index) < collection.KitCount(index))
            {
                int next = collection.PurchasedLevel(index) + 1;
                RefreshCard(next);
                Confirm(collection.DefinitionAt(index).UpgradePrice(next));
                return;
            }

            RebuildList(index);
        }

        private bool Confirm(int price)
        {
            if (price <= 0 || price > collection.Credits)
                return false;
            if (confirming)
                return true;

            confirming = true;
            actionLabel.text = $"ONAYLA · {price} KR";
            return false;
        }

        public void CycleKit()
        {
            int index = ShownIndex;
            if (index < 0 || !collection.IsOwned(index))
                return;

            int last = Mathf.Min(collection.KitCount(index), collection.PurchasedLevel(index) + 1);
            RefreshCard((shownLevel + 1) % (last + 1));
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
            if (sortBySpeed)
            {
                int speedOrder = collection.RatingsAt(right).Speed.CompareTo(collection.RatingsAt(left).Speed);
                if (speedOrder != 0)
                    return speedOrder;
            }

            int byNumber = a.CatalogNumber.CompareTo(b.CatalogNumber);
            return byNumber != 0 ? byNumber : string.CompareOrdinal(a.VehicleId, b.VehicleId);
        }

        private void RefreshCard(int? preview = null)
        {
            confirming = false;
            if (balanceLabel != null)
                balanceLabel.text = $"{collection.Credits} KR";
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
            shownLevel = hasVehicle ? preview ?? collection.Level(index) : 0;
            collection.ShowPreview(index, shownLevel);
            if (!hasVehicle)
                return;

            VehicleDefinition vehicle = collection.DefinitionAt(index);
            bool owned = collection.IsOwned(index);
            bool selected = index == collection.SelectedIndex;
            titleText.text = $"#{vehicle.CatalogNumber:000}  {vehicle.DisplayName}";
            statusLabel.Show(selected ? VehicleStatus.Selected : owned ? VehicleStatus.Owned : VehicleStatus.Locked);
            int purchased = collection.PurchasedLevel(index);
            int equipped = collection.Level(index);
            bool lockedKit = shownLevel > purchased;
            bool canUpgrade = purchased < collection.KitCount(index);
            bool changing = shownLevel != equipped;

            kitButton.SetActive(owned && collection.KitCount(index) > 0);
            kitLabel.text = shownLevel == 0 ? "MOD · STOK" : $"MOD · SV {shownLevel}";
            selectButton.SetActive(!selected || changing || canUpgrade);

            if (!owned)
                actionLabel.text = Offer("SATIN AL", vehicle.Price);
            else if (lockedKit)
                actionLabel.text = Offer("SATIN AL", vehicle.UpgradePrice(shownLevel));
            else if (changing)
                actionLabel.text = "TAK";
            else if (!selected)
                actionLabel.text = "SEÇ";
            else if (canUpgrade)
                actionLabel.text = Offer("YÜKSELT", vehicle.UpgradePrice(purchased + 1));

            var current = collection.RatingsAt(index);
            var shown = vehicle.RatingsAt(shownLevel);
            SetBar(speedFill, speedLabel, "Hız", current.Speed, shown.Speed);
            SetBar(accelerationFill, accelerationLabel, "İvme", current.Acceleration, shown.Acceleration);
            SetBar(gripFill, gripLabel, "Tutuş", current.Grip, shown.Grip);
            SetBar(brakingFill, brakingLabel, "Fren", current.Braking, shown.Braking);
        }

        private string Offer(string verb, int price) => price > collection.Credits
            ? $"YETERSİZ · {price} KR" : $"{verb} · {price} KR";

        private static void SetBar(RectTransform fill, TMP_Text label, string title, int current, int rating)
        {
            if (label != null)
            {
                int delta = rating - current;
                label.text = delta == 0 ? $"{title}  {rating}" : $"{title}  {rating} ({delta:+0;-0})";
            }
            Vector2 anchor = fill.anchorMax;
            anchor.x = Mathf.Clamp01(rating / 100f);
            fill.anchorMax = anchor;
        }

        public void OpenInspect()
        {
            if (ShownIndex < 0 || browseLayer == null || inspectLayer == null)
                return;

            RefreshCard(shownLevel);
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
