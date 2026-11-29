using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes;

namespace MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.GameOptions
{
    public class GameOptionSettingsManager
    {
        private readonly Dictionary<object, object> woData;

        public List<KogamaSettingValueWrapperBase> GetOptions { get => default; }

        public GameOptionSettingsManager(Dictionary<object, object> woData) { }

        private static List<KogamaSettingValueWrapperBase> GetSettingsSettingsList(KogamaSettingWrapperBase root) { return default; }
    }
}
