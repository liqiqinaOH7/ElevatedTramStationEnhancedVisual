using Colossal.Entities;
using Colossal.IO.AssetDatabase.Internal;
using Game.Buildings;
using Game.Common;
using Game.Prefabs;
using ElevatedTramStationEnhancedVisual;
using ElevatedTramStationEnhancedVisual.BridgeWE;
using System;
using System.Collections.Generic;
using System.Linq;
using Game.Routes;
using Game.UI;
using Unity.Entities;
using UnityEngine;
using Color = UnityEngine.Color;
using SubObject = Game.Objects.SubObject;

namespace ElevatedTramStationEnhancedVisual.Formulas
{
    public static class LinesUtils
    {
        private const string SUBBUILDING_ONLY_VAR = "SUBBUILDING_ONLY";
        private const string INVERSE_ORDER = "INVERSE_ORDER";
        internal const string LINETYPE_VAR = "lineType";
        private const string CURRENT_INDEX_VAR = "$idx";
        
        private static NameSystem _nameSystem;

        // REMOVED CACHE FOR DEBUGGING
        // private static readonly Dictionary<Entity, (HashSet<LineDescriptor> desc, int frameCalcuated)> m_cacheData = new Dictionary<Entity, (HashSet<LineDescriptor> desc, int frameCalcuated)>();

        private static HashSet<LineDescriptor> GetLines(EntityManager entityManager, Entity selectedEntity, bool iterateToOwner)
        {
            var lineNumberList = new HashSet<LineDescriptor>();
            try {
                if (iterateToOwner)
                {
                    int safetyCounter = 0;
                    while (entityManager.TryGetComponent<Owner>(selectedEntity, out var buildingOwner))
                    {
                        var nextEntity = buildingOwner.m_Owner;
                        if (nextEntity == Entity.Null || nextEntity == selectedEntity) break;
                        selectedEntity = nextEntity;
                        safetyCounter++;
                        if (safetyCounter > 50) {
                           Mod.log.Warn($"GetLines: Infinite owner loop detected for {selectedEntity}");
                           break; 
                        }
                    }
                }

                if (!entityManager.Exists(selectedEntity)) return lineNumberList;

                ExtractLines(entityManager, selectedEntity, lineNumberList);
                
                if (entityManager.TryGetBuffer(selectedEntity, true, out DynamicBuffer<SubObject> subObjects))
                {
                    foreach (var subObject in subObjects)
                    {
                        ExtractLines(entityManager, subObject.m_SubObject, lineNumberList);
                    }
                }
                
                if (entityManager.TryGetBuffer(selectedEntity, true, out DynamicBuffer<InstalledUpgrade> upgrades))
                {
                    // Avoid recursion for now to simplify debugging, or handle it carefully
                    foreach (var upgrade in upgrades)
                    {
                         // Simple extraction for upgrades instead of full recursion to avoid stack overflow risks
                         ExtractLines(entityManager, upgrade.m_Upgrade, lineNumberList);
                    }
                }
            } catch (Exception e) {
                Mod.log.Error($"Error in GetLines: {e}");
            }
            return lineNumberList;
        }

        private static void ExtractLines(EntityManager entityManager, Entity selectedEntity, HashSet<LineDescriptor> lineNumberList)
        {
            if (entityManager.TryGetBuffer(selectedEntity, true, out DynamicBuffer<ConnectedRoute> routes))
            {
                foreach (var route in routes)
                {
                    if (entityManager.TryGetComponent<Owner>(route.m_Waypoint, out var owner)
                        && entityManager.TryGetComponent<PrefabRef>(owner.m_Owner, out var prefabRef)
                        && entityManager.TryGetComponent<TransportLineData>(prefabRef.m_Prefab, out var lineData)
                        && entityManager.TryGetComponent<Game.Routes.Color>(owner.m_Owner, out var lineColor)
                        && entityManager.TryGetComponent<RouteNumber>(owner.m_Owner, out var lineNumber)
                        )
                    {
                        lineNumberList.Add(
                            new LineDescriptor(
                                owner.m_Owner,
                                lineData.m_TransportType,
                                lineData.m_CargoTransport,
                                lineData.m_PassengerTransport, 
                                WERouteFn.GetTransportLineNumber(owner.m_Owner),
                                lineNumber.m_Number,
                                GetSmallLineName(owner, lineNumber),
                                lineColor.m_Color
                            )
                        );
                    }
                }
            }
        }

        private static string GetSmallLineName(Owner owner, RouteNumber routeNumber)
        {
            var lineName = _nameSystem.GetRenderedLabelName(owner.m_Owner).Split(' ').LastOrDefault();
            return (lineName != null && lineName.Length >= 1 && lineName.Length <= 3) ? lineName : routeNumber.m_Number.ToString();
        }
        
        internal static HashSet<LineDescriptor> GetFilteredLinesList(Entity buildingRef, string lineType, bool iterateToOwner)
        {
            // Removed Mock logic
            var entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
            if (_nameSystem == null) _nameSystem = World.DefaultGameObjectInjectionWorld.GetOrCreateSystemManaged<NameSystem>();
            var lineNumberList = GetLines(entityManager, buildingRef, iterateToOwner);

            if (lineType == "All")
            {
                return lineNumberList;
            }

            var types = lineType.Split(',');
            var lineTypesList = new List<TransportType>();
            foreach (var t in types)
            {
                if (Enum.TryParse<TransportType>(t, out var result))
                {
                    lineTypesList.Add(result);
                }
            }

            return lineTypesList.Count > 0
                ? new HashSet<LineDescriptor>(lineNumberList.Where(x => lineTypesList.Contains(x.TransportType)))
                : lineNumberList;
        }

        private static LineDescriptor GetLine(Entity buildingRef, int index, string lineType, bool iterateToOwner, bool inverse)
        {
            var filteredLine = GetFilteredLinesList(buildingRef, lineType, iterateToOwner);
            if (inverse)
            {
                return filteredLine.OrderByDescending(t => t.GetOrderingIndex()).ElementAtOrDefault(index);
            }

            return filteredLine.OrderBy(t => t.GetOrderingIndex()).ElementAtOrDefault(index);
        }

        public static int GetLineCount(Entity buildingRef, Dictionary<string, string> vars)
        {
             if (vars.TryGetValue(LINETYPE_VAR, out var lineType)) {
                 return GetFilteredLinesList(buildingRef, lineType, !vars.ContainsKey(SUBBUILDING_ONLY_VAR)).Count;
             }
             return -1;
        }

        public static int WillShowNthLine(Entity buildingRef, Dictionary<string, string> vars)
        {
            if (vars.TryGetValue(CURRENT_INDEX_VAR, out var idxStr) && int.TryParse(idxStr, out int idx) && vars.TryGetValue(LINETYPE_VAR, out var lineType))
            {
                var count = GetFilteredLinesList(buildingRef, lineType, !vars.ContainsKey(SUBBUILDING_ONLY_VAR)).Count;
                return count - idx;
            }
            return -1;
        }
           

        public static LineDescriptor GetLineData(Entity buildingRef, Dictionary<string, string> vars)
        {
             try
             {
                 if (vars.TryGetValue(CURRENT_INDEX_VAR, out var idxStr) && int.TryParse(idxStr, out int idx) && vars.TryGetValue(LINETYPE_VAR, out var lineType))
                 {
                     return GetLine(buildingRef, idx, lineType, !vars.ContainsKey(SUBBUILDING_ONLY_VAR), vars.ContainsKey(INVERSE_ORDER));
                 }
             }
             catch (Exception e)
             {
                 Mod.log.Error(e);
             }
             // Return a safe dummy object instead of null to prevent WE crashes
             return new LineDescriptor(Entity.Null, TransportType.Bus, false, false, "", 0, "", Color.white);
        }
    }
}
