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
        }

        private const string SelectionKey = "DriftGame.Garage.SelectedVehicle";
        private const string OwnershipPrefix = "DriftGame.Garage.Owned.";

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

                if (!ids.Add(entry.definition.VehicleId) || !models.Add(entry.model))
                {
                    Debug.LogError($"Koleksiyonda aynı araç kimliği veya sahne modeli iki kez kullanılmış: {entry.definition.VehicleId}", this);
                    return false;
                }
            }

            bool changed = false;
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

        public void Select(int index)
        {
            if (!IsReady || index < 0 || index >= Count || !IsOwned(index) || index == SelectedIndex)
                return;

            SelectedIndex = index;
            PlayerPrefs.SetString(SelectionKey, DefinitionAt(index).VehicleId);
            PlayerPrefs.Save();
        }

        // An empty filter uses -1 to clear the display until the next preview.
        public void ShowPreview(int index)
        {
            for (int i = 0; i < Count; i++)
            {
                GameObject model = vehicles[i].model;
                if (model != null && model.activeSelf != (i == index))
                    model.SetActive(i == index);
            }
        }
    }
}
