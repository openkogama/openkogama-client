using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes
{
    public class KogamaSettingsCollectionBase : KogamaSettingWrapperBase
    {
        protected readonly Dictionary<string, KogamaSettingWrapperBase> children;

        public Dictionary<string, KogamaSettingWrapperBase> Children { get => default; }

        public KogamaSettingsCollectionBase(string key, KogamaSettingsCollectionBase kogamaSettingsCollection) { }

        public virtual void AddChild(KogamaSettingWrapperBase kogamaSetting) { }
        public virtual KogamaSettingsCollectionBase CopyWithOutChildren(KogamaSettingsCollectionBase parent) { return default; }
        public override string ToString() { return default; }
    }
}
