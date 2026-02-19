using System.Collections.Generic;
using Unity.Entities;
using ElevatedTramStationEnhancedVisual.Systems;
using Game.Prefabs;
using static ElevatedTramStationEnhancedVisual.Settings;

namespace ElevatedTramStationEnhancedVisual.Formulas
{
    public static class DisplaySettings
    {
        private const string Square = "LineBgSquare";
        private const string Circle = "LineBgCircle";
        private const string Triangle = "LineBgTriangle";
        private const string Diamond = "LineBgDiamond";
        private const string Pentagon = "LineBgPentagon";
        private const string Hexagon = "LineBgHexagon";

        public static string GetShapeIcon(Entity buildingRef, Dictionary<string, string> vars)
        {
            var lineData = LinesUtils.GetLineData(buildingRef, vars);
            if (lineData != null && lineData.Entity != Entity.Null)
            {
                switch (lineData.TransportType)
                {
                    case TransportType.Bus: return GetShapeIcon(ETSEV_SettingSystem.Instance.BusLineIndicatorShape);
                    case TransportType.Train: return GetShapeIcon(ETSEV_SettingSystem.Instance.TrainLineIndicatorShape);
                    case TransportType.Tram: return GetShapeIcon(ETSEV_SettingSystem.Instance.TramLineIndicatorShape);
                    default: return GetShapeIcon(ETSEV_SettingSystem.Instance.SubwayLineIndicatorShape);
                }
            }
            return Square;
        }

        private static string GetShapeIcon(LineIndicatorShapeOptions shape)
        {
            switch (shape)
            {
                case LineIndicatorShapeOptions.Square: return Square;
                case LineIndicatorShapeOptions.Circle: return Circle;
                case LineIndicatorShapeOptions.Diamond: return Diamond;
                case LineIndicatorShapeOptions.Pentagon: return Pentagon;
                case LineIndicatorShapeOptions.Hexagon: return Hexagon;
                case LineIndicatorShapeOptions.Triangle: return Triangle;
                default: return Square;
            }
        }
    }
}
