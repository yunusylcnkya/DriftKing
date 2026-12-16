using System;
using System.Collections.Generic;
using UnityEngine;
using DriftGame.Data;

namespace DriftGame.Frontend
{
    [DisallowMultipleComponent]
    public sealed class GarageVehicleCollection : MonoBehaviour
    {
        [Serializable]
        private sealed class Entry
        {
            public VehicleDefinition definition;
            public GameObject model;
            public GameObject[] kits = Array.Empty<GameObject>();
            [NonSerialized] public GameObject kitInstance;
            [NonSerialized] public int previewLevel;
        }

        private const string SelectionKey = "DriftGame.Garage.SelectedVehicle";
        private const string OwnershipPrefix = "DriftGame.Garage.Owned.";

        private const string BalanceKey = "DriftGame.Garage.Credits";
        private const string LevelPrefix = "DriftGame.Garage.Level.";
        private const string PurchasedPrefix = "DriftGame.Garage.PurchasedLevel.";
        [SerializeField, Min(0)] private int initialCredits = 10000;
        public int Credits => PlayerPrefs.GetInt(BalanceKey, initialCredits);

        [SerializeField] private Entry[] vehicles = Array.Empty<Entry>();

        public int Count => vehicles?.Length ?? 0;
        public int SelectedIndex { get; private set; } = -1;
        public bool IsReady { get; private set; }

        private void Awake()
        {
            Initialize();
        }

        public bool Initialize()
        {
            if (IsReady)
                return true;

            var ids = new HashSet<string>(StringComparer.Ordinal);
            var models = new HashSet<GameObject>();
            for (int i = 0; i < Count; i++)
            {
                Entry entry = vehicles[i];
                if (entry == null || entry.definition == null || entry.model == null
                    || string.IsNullOrWhiteSpace(entry.definition.VehicleId)
                    || string.IsNullOrWhiteSpace(entry.definition.DisplayName))
                {
                    Debug.LogError($"Araç {i + 1} için Definition, Model, Vehicle Id ve Display Name alanlarını doldur.", this);
                    return false;
                }

                if (entry.kits == null || entry.kits.Length > 2 || Array.Exists(entry.kits, kit => kit == null))
                {
                    Debug.LogError($"Eksik veya geçersiz mod: {entry.definition.VehicleId}", this);
                    return false;
                }

                if (!ids.Add(entry.definition.VehicleId) || !models.Add(entry.model))
                {
                    Debug.LogError($"Koleksiyonda aynı araç kimliği veya sahne modeli iki kez kullanılmış: {entry.definition.VehicleId}", this);
                    return false;
                }
            }

            bool changed = false;
            if (!PlayerPrefs.HasKey(BalanceKey))
            {
                PlayerPrefs.SetInt(BalanceKey, initialCredits);
                changed = true;
            }
            int firstOwned = -1;
            string savedId = PlayerPrefs.GetString(SelectionKey, string.Empty);
            for (int i = 0; i < Count; i++)
            {
                VehicleDefinition vehicle = DefinitionAt(i);
                if (vehicle.OwnedAtStart && !IsOwned(i))
                {
                    PlayerPrefs.SetInt(OwnershipPrefix + vehicle.VehicleId, 1);
                    changed = true;
                }

                if (!IsOwned(i))
                    continue;

                if (firstOwned < 0)
                    firstOwned = i;
                if (vehicle.VehicleId == savedId)
                    SelectedIndex = i;
            }

            if (firstOwned < 0)
            {
                Debug.LogError("Başlangıç aracını ekle ve Vehicle Definition üzerinde Owned At Start kutusunu işaretle.", this);
                return false;
            }

            if (SelectedIndex < 0)
            {
                SelectedIndex = firstOwned;
                PlayerPrefs.SetString(SelectionKey, DefinitionAt(firstOwned).VehicleId);
                changed = true;
            }

            if (changed)
                PlayerPrefs.Save();

            IsReady = true;
            ShowPreview(SelectedIndex);
            return true;
        }

        public VehicleDefinition DefinitionAt(int index) => vehicles[index].definition;

        public bool IsOwned(int index)
        {
            return PlayerPrefs.GetInt(OwnershipPrefix + DefinitionAt(index).VehicleId, 0) == 1;
        }

        public bool TryBuy(int index)
        {
            if (!IsReady || index < 0 || index >= Count || IsOwned(index))
                return false;

            VehicleDefinition vehicle = DefinitionAt(index);
            int balance = Credits;
            if (vehicle.Price <= 0 || vehicle.Price > balance)
                return false;

            PlayerPrefs.SetInt(BalanceKey, balance - vehicle.Price);
            PlayerPrefs.SetInt(OwnershipPrefix + vehicle.VehicleId, 1);
            Select(index);
            return true;
        }

        public int KitCount(int index) => vehicles[index].kits.Length;

        public int PurchasedLevel(int index) => IsOwned(index)
            ? Mathf.Clamp(PlayerPrefs.GetInt(PurchasedPrefix + DefinitionAt(index).VehicleId, 0), 0, KitCount(index))
            : 0;

        // Legacy saves stored a free visual preference, not proof of purchase.
        public int Level(int index) =>
            Mathf.Clamp(PlayerPrefs.GetInt(LevelPrefix + DefinitionAt(index).VehicleId, 0), 0, PurchasedLevel(index));

        public VehicleDefinition.Ratings RatingsAt(int index) => DefinitionAt(index).RatingsAt(Level(index));

        private bool CanModify(int index) =>
            IsReady && index >= 0 && index < Count && IsOwned(index);

        public bool TryBuyUpgrade(int index, int level)
        {
            if (!CanModify(index) || level != PurchasedLevel(index) + 1 || level > KitCount(index))
                return false;

            VehicleDefinition vehicle = DefinitionAt(index);
            int cost = vehicle.UpgradePrice(level);
            int balance = Credits;
            if (cost <= 0 || cost > balance)
                return false;

            PlayerPrefs.SetInt(BalanceKey, balance - cost);
            PlayerPrefs.SetInt(PurchasedPrefix + vehicle.VehicleId, level);
            Equip(index, level);
            return true;
        }

        public bool TryEquip(int index, int level)
        {
            if (!CanModify(index) || level < 0 || level > PurchasedLevel(index))
                return false;

            Equip(index, level);
            return true;
        }

        private void Equip(int index, int level)
        {
            PlayerPrefs.SetInt(LevelPrefix + DefinitionAt(index).VehicleId, level);
            PlayerPrefs.Save();
            ShowPreview(index);
        }

        public void Select(int index)
        {
            if (!IsReady || index < 0 || index >= Count || !IsOwned(index) || index == SelectedIndex)
                return;

            SelectedIndex = index;
            PlayerPrefs.SetString(SelectionKey, DefinitionAt(index).VehicleId);
            PlayerPrefs.Save();
        }

        // An empty filter uses -1 to clear the display until the next preview.
        public void ShowPreview(int index, int? preview = null)
        {
            for (int i = 0; i < Count; i++)
            {
                Entry entry = vehicles[i];
                int level = i == index ? Level(i) : 0;
                if (i == index && preview.HasValue && IsOwned(i))
                    level = Mathf.Clamp(preview.Value, 0, Mathf.Min(KitCount(i), PurchasedLevel(i) + 1));
                if (level != entry.previewLevel)
                {
                    if (entry.kitInstance != null)
                    {
                        entry.kitInstance.SetActive(false);
                        Destroy(entry.kitInstance);
                        entry.kitInstance = null;
                    }
                    if (level > 0)
                        entry.kitInstance = Instantiate(entry.kits[level - 1], entry.model.transform.parent, false);
                    entry.previewLevel = level;
                }
                entry.model.SetActive(i == index && level == 0);
            }
        }
    }
}
