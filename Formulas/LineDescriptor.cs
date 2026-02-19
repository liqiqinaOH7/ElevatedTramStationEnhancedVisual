using Game.Prefabs;
using ElevatedTramStationEnhancedVisual.Systems;
using Unity.Entities;
using static ElevatedTramStationEnhancedVisual.Settings;

namespace ElevatedTramStationEnhancedVisual.Formulas
{
    public class LineDescriptor(
        Entity entity,
        TransportType transportType,
        bool isCargo,
        bool isPassenger,
        string acronym,
        int number,
        string smallName,
        UnityEngine.Color color)
    {
        public Entity Entity { get; } = entity;
        public TransportType TransportType { get; } = transportType;
        public bool IsCargo { get; } = isCargo;
        public bool IsPassenger { get; } = isPassenger;
        public string Acronym { get; } = acronym;
        public int Number { get; } = number;
        public string SmallName { get; } = smallName;
        public UnityEngine.Color Color { get; } = color;

        public override int GetHashCode()
        {
            return Entity.GetHashCode();
        }

        public override bool Equals(object obj)
        {
            return obj is LineDescriptor descriptor &&
                   Entity.Equals(descriptor.Entity) &&
                   TransportType == descriptor.TransportType &&
                   IsCargo == descriptor.IsCargo &&
                   IsPassenger == descriptor.IsPassenger &&
                   Acronym == descriptor.Acronym &&
                   Number == descriptor.Number &&
                   SmallName == descriptor.SmallName &&
                   Color.Equals(descriptor.Color);
        }

        public string GetDisplayName()
        {
            return ETSEV_SettingSystem.Instance.LineDisplayName switch
            {
                LineDisplayNameOptions.Custom => SmallName,
                LineDisplayNameOptions.WriteEverywhere => Acronym,
                LineDisplayNameOptions.Generated => Number.ToString(),
                _ => SmallName
            };
        }

        public string GetOrderingIndex()
        {
            return ETSEV_SettingSystem.Instance.LineDisplayName switch
            {
                LineDisplayNameOptions.Custom => SmallName,
                LineDisplayNameOptions.WriteEverywhere => Acronym,
                LineDisplayNameOptions.Generated => Number.ToString(),
                _ => SmallName
            };
        }
    }
}
