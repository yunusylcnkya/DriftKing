using UnityEngine;

namespace DriftGame.Frontend
{
    [CreateAssetMenu(menuName = "Drift Game/Vehicle Definition", fileName = "VD_NewVehicle")]
    public sealed class VehicleDefinition : ScriptableObject
    {
        [SerializeField] private string vehicleId;
        [SerializeField] private string displayName;
        [SerializeField, Min(1)] private int catalogNumber = 1;
        [SerializeField] private bool ownedAtStart;

        [Header("Display ratings (0–100)")]
        [SerializeField, Range(0, 100)] private int speed;
        [SerializeField, Range(0, 100)] private int acceleration;
        [SerializeField, Range(0, 100)] private int grip;
        [SerializeField, Range(0, 100)] private int braking;

        public string VehicleId => vehicleId;
        public string DisplayName => displayName;
        public int CatalogNumber => catalogNumber;
        public bool OwnedAtStart => ownedAtStart;
        public int Speed => speed;
        public int Acceleration => acceleration;
        public int Grip => grip;
        public int Braking => braking;
    }
}
