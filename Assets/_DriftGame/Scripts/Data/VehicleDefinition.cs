using UnityEngine;

namespace DriftGame.Data
{
    [CreateAssetMenu(menuName = "Drift Game/Vehicle Definition", fileName = "VD_NewVehicle")]
    public sealed class VehicleDefinition : ScriptableObject
    {
        [SerializeField] private string vehicleId;
        [SerializeField] private string displayName;
        [SerializeField, Min(1)] private int catalogNumber = 1;
        [SerializeField] private bool ownedAtStart;
        [SerializeField, Min(0)] private int price;

        [Header("Upgrade prices (KR)")]
        [SerializeField, Min(1)] private int stageOnePrice = 250;
        [SerializeField, Min(1)] private int stageTwoPrice = 500;

        [Header("Stock ratings (0–100)")]
        [SerializeField, Range(0, 100)] private int speed;
        [SerializeField, Range(0, 100)] private int acceleration;
        [SerializeField, Range(0, 100)] private int grip;
        [SerializeField, Range(0, 100)] private int braking;

        public string VehicleId => vehicleId;
        public string DisplayName => displayName;
        public int CatalogNumber => catalogNumber;
        public bool OwnedAtStart => ownedAtStart;
        public int Price => price;
        public int Speed => speed;
        public int Acceleration => acceleration;
        public int Grip => grip;
        public int Braking => braking;

        public int UpgradePrice(int level) => level switch
        {
            1 => stageOnePrice,
            2 => stageTwoPrice,
            _ => 0
        };

        public readonly struct Ratings
        {
            public readonly int Speed, Acceleration, Grip, Braking;

            public Ratings(int speed, int acceleration, int grip, int braking)
            {
                Speed = speed;
                Acceleration = acceleration;
                Grip = grip;
                Braking = braking;
            }
        }

        public Ratings RatingsAt(int level)
        {
            // Bonuses are cumulative. Reserve one point for the last kit on high-rated cars.
            int Boost(int stock, int first, int second) => level switch
            {
                1 => Mathf.Max(stock, Mathf.Min(99, stock + first)),
                2 => Mathf.Min(100, stock + second),
                _ => stock
            };

            return new Ratings(Boost(speed, 5, 12), Boost(acceleration, 7, 15),
                Boost(grip, 4, 11), Boost(braking, 4, 10));
        }
    }
}
