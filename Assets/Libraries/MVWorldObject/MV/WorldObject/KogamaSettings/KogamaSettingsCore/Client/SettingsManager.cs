using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes;

namespace MV.WorldObject.KogamaSettings.KogamaSettingsCore.Client
{
    public class SettingsManager
    {
        private readonly SettingsReporter settingsReporter;

        public SettingsManager(SettingsReporter settingsReporter) { }

        public void UpdateSetting(KogamaSettingWrapperBase obj) { }
        public void RemoveSetting(KogamaSettingWrapperBase obj) { }
        public void Submit() { }
    }
}
