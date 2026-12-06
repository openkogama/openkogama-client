using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes
{
    public class KogamaSettingsCollectionBase : KogamaSettingWrapperBase
    {
        protected readonly Dictionary<string, KogamaSettingWrapperBase> children = new Dictionary<string, KogamaSettingWrapperBase>();

        public Dictionary<string, KogamaSettingWrapperBase> Children => children;

        public KogamaSettingsCollectionBase(string key, KogamaSettingsCollectionBase kogamaSettingsCollection)
            : base(key, kogamaSettingsCollection)
        {
        }

        public virtual void AddChild(KogamaSettingWrapperBase kogamaSetting)
        {
            children.Add(kogamaSetting.Key, kogamaSetting);
        }

        public virtual KogamaSettingsCollectionBase CopyWithOutChildren(KogamaSettingsCollectionBase parent)
        {
            return new KogamaSettingsCollectionBase(Key, parent);
        }

        public override string ToString()
        {
            return string.Format(Key);
        }
    }
}
