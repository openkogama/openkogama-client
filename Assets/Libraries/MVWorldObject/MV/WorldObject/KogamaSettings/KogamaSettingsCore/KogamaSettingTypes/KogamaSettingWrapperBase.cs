using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes
{
    public abstract class KogamaSettingWrapperBase
    {
        private readonly string key;

        public KogamaSettingsCollectionBase Parent { get; private set; }
        public string Key { get => default; }

        protected KogamaSettingWrapperBase(string key, KogamaSettingsCollectionBase parent) { }
    }
}
