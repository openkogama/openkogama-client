using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.MetaData
{
    public class ProfileSettingsState
    {
        public Dictionary<SettingsPlatform, Dictionary<ProfileSettingKey, object>> ProfileSettingsData;

        public ProfileSettingsState() { }

        public object GetProfileSettingValue(SettingsPlatform settingsPlatform, ProfileSettingKey key) { return default; }
        public static Dictionary<ProfileSettingKey, object> GetDefaultProfileSettingsValues(SettingsPlatform platform) { return default; }
    }
}
