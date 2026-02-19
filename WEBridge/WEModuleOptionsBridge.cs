using System;
using System.Collections.Generic;
using System.Reflection;

namespace ElevatedTramStationEnhancedVisual.BridgeWE
{
    internal static class WEModuleOptionsBridge
    {
        public static bool RegisterOptions(Assembly mainAssembly, Dictionary<string, (int, object)> options) => throw new NotImplementedException("Stub only!");

        public static (int, object) AsBooleanOptionData(Func<bool> getter, Action<bool> setter) => throw new NotImplementedException("Stub only!");
        public static (int, object) AsDropdownOptionData(Func<string> getter, Action<string> setter, Func<Dictionary<string, string>> optionsLister_value_displayNameI18n) => throw new NotImplementedException("Stub only!");
        public static (int, object) AsSectionTitleOptionData() => throw new NotImplementedException("Stub only!");
        public static (int, object) AsButtonRowOptionData(Action<string> handler, Func<Dictionary<string, string>> optionsLister_value_displayNameI18n) => throw new NotImplementedException("Stub only!");
        public static (int, object) AsSliderOptionData(Func<float> getter, Action<float> setter, float min = float.MinValue, float max = float.MaxValue) => throw new NotImplementedException("Stub only!");
        public static (int, object) AsFilePickerOptionData(Func<string> getter, Action<string> setter, string promptText, string initialPath, string fileExtension = "*") => throw new NotImplementedException("Stub only!");
        public static (int, object) AsColorPickerOptionData(Func<UnityEngine.Color> getter, Action<UnityEngine.Color> setter) => throw new NotImplementedException("Stub only!");
        public static (int, object) AsSpacerOptionData() => throw new NotImplementedException("Stub only!");
        public static (int, object) AsTextInputOptionData(Func<string> getter, Action<string> setter) => throw new NotImplementedException("Stub only!");
        public static (int, object) AsMultiLineTextInputOptionData(Func<string> getter, Action<string> setter) => throw new NotImplementedException("Stub only!");
        public static void ForceReloadOptions() => throw new NotImplementedException("Stub only!");

        internal static WEOptionsBuilder CreateBuilder(Assembly assembly, string localePrefix)
            => new WEOptionsBuilder(assembly, localePrefix);
    }
}
