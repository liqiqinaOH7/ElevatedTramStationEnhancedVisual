using System;
using System.Collections.Generic;
using System.Reflection;

namespace ElevatedTramStationEnhancedVisual.BridgeWE
{
    internal class WEOptionsBuilder
    {
        private readonly Assembly _assembly;
        private readonly string _localePrefix;
        private readonly Dictionary<string, (int, object)> _options = new Dictionary<string, (int, object)>();

        internal WEOptionsBuilder(Assembly assembly, string localePrefix)
        {
            _assembly = assembly;
            _localePrefix = localePrefix;
        }

        public WEOptionsBuilder Section(string sectionName)
        {
            _options[$"{_localePrefix}[{sectionName}]"] = WEModuleOptionsBridge.AsSectionTitleOptionData();
            return this;
        }

        public WEOptionsBuilder Boolean(string optionName, Func<bool> getter, Action<bool> setter)
        {
            _options[$"{_localePrefix}[{optionName}]"] = WEModuleOptionsBridge.AsBooleanOptionData(getter, setter);
            return this;
        }

        public WEOptionsBuilder Dropdown(string optionName, Func<string> getter, Action<string> setter, Func<Dictionary<string, string>> optionsProvider)
        {
            _options[$"{_localePrefix}[{optionName}]"] = WEModuleOptionsBridge.AsDropdownOptionData(getter, setter, optionsProvider);
            return this;
        }

        public WEOptionsBuilder ButtonRow(string optionName, Action<string> handler, Func<Dictionary<string, string>> buttonsProvider)
        {
            _options[$"{_localePrefix}[{optionName}]"] = WEModuleOptionsBridge.AsButtonRowOptionData(handler, buttonsProvider);
            return this;
        }

        public WEOptionsBuilder Slider(string optionName, Func<float> getter, Action<float> setter, float min = float.MinValue, float max = float.MaxValue)
        {
            _options[$"{_localePrefix}[{optionName}]"] = WEModuleOptionsBridge.AsSliderOptionData(getter, setter, min, max);
            return this;
        }

        public WEOptionsBuilder FilePicker(string optionName, Func<string> getter, Action<string> setter, string promptText, string initialPath, string fileExtension = "*")
        {
            _options[$"{_localePrefix}[{optionName}]"] = WEModuleOptionsBridge.AsFilePickerOptionData(getter, setter, promptText, initialPath, fileExtension);
            return this;
        }

        public WEOptionsBuilder ColorPicker(string optionName, Func<UnityEngine.Color> getter, Action<UnityEngine.Color> setter)
        {
            _options[$"{_localePrefix}[{optionName}]"] = WEModuleOptionsBridge.AsColorPickerOptionData(getter, setter);
            return this;
        }
        
        public WEOptionsBuilder Spacer(string optionName)
        {
             _options[$"{_localePrefix}[{optionName}]"] = WEModuleOptionsBridge.AsSpacerOptionData();
             return this;
        }

        public WEOptionsBuilder TextInput(string optionName, Func<string> getter, Action<string> setter)
        {
            _options[$"{_localePrefix}[{optionName}]"] = WEModuleOptionsBridge.AsTextInputOptionData(getter, setter);
            return this;
        }

        public WEOptionsBuilder MultiLineTextInput(string optionName, Func<string> getter, Action<string> setter)
        {
            _options[$"{_localePrefix}[{optionName}]"] = WEModuleOptionsBridge.AsMultiLineTextInputOptionData(getter, setter);
            return this;
        }

        public bool Register()
        {
            return WEModuleOptionsBridge.RegisterOptions(_assembly, _options);
        }
    }
}
