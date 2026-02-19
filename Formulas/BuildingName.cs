using Colossal.Entities;
using Game.Common;
using Game.SceneFlow;
using Game.UI;
using System;
using System.Collections.Generic;
using Unity.Entities;

namespace ElevatedTramStationEnhancedVisual.Formulas
{
    internal static class BuildingName
    {
        private static NameSystem _nameSystem;

        private static readonly Func<Entity, string> GetMainBuildingNameBinding = (buildingRef) =>
        {
            // LOGGING ADDED
            Console.WriteLine($"[ElevatedTramStationEnhancedVisual] GetMainBuildingName called for entity {buildingRef.Index}");
            if (_nameSystem == null) _nameSystem = World.DefaultGameObjectInjectionWorld.GetOrCreateSystemManaged<NameSystem>();
            var entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
            
            Entity ownerEnt = buildingRef;
            while (entityManager.TryGetComponent<Owner>(ownerEnt, out var owner) && owner.m_Owner != Entity.Null)
            {
                ownerEnt = owner.m_Owner;
            }
            
            var name = _nameSystem.GetRenderedLabelName(ownerEnt);
            Console.WriteLine($"[ElevatedTramStationEnhancedVisual] Found name: {name}");
            return name;
        };

        private static readonly Func<Entity, string> GetBuildingNameBinding = (buildingRef) =>
        {
             if (_nameSystem == null) _nameSystem = World.DefaultGameObjectInjectionWorld.GetOrCreateSystemManaged<NameSystem>();
             return _nameSystem.GetRenderedLabelName(buildingRef);
        };

        private static string GetEntranceLocalizedName()
        {
             if (GameManager.instance.localizationManager.activeDictionary.TryGetValue("StationEntranceVisuals.Entrance", out var result) && result.Length > 0)
             {
                 return result;
             }
             return "Entrance";
        }

        public static string GetBuildingName(Entity buildingRef) => GetBuildingNameBinding?.Invoke(buildingRef) ?? "<???>";

        public static string GetMainBuildingName(Entity buildingRef) => GetMainBuildingNameBinding?.Invoke(buildingRef) ?? "<???>";

        public static string GetPlatformLocalizedName(Entity buildingRef, Dictionary<string, string> vars)
        {
            if (vars.TryGetValue("platform#", out var platform))
            {
                var prefix = "Platform";
                if (GameManager.instance.localizationManager.activeDictionary.TryGetValue("StationEntranceVisuals.Platform", out var result) && result.Length > 0)
                {
                    prefix = result;
                }
                return $"{prefix} {platform}";
            }
            return "";
        }

        public static string GetEntranceLocalizedName(Entity buildingRef, Dictionary<string, string> vars)
        {
            if (vars.TryGetValue("entrance#", out var entrance))
            {
                return $"{GetEntranceLocalizedName()} {entrance}";
            }

            if (vars.TryGetValue("subBuilding", out _))
            {
                return GetBuildingName(buildingRef);
            }

            return "";
        }
    }
}
