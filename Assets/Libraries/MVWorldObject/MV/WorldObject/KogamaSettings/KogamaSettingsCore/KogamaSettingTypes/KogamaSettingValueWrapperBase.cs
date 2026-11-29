using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore;

namespace MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes
{
    public abstract class KogamaSettingValueWrapperBase : KogamaSettingWrapperBase
    {
        private Action<KogamaSettingValueWrapperBase> OnValueChange;

        public abstract IKogamaSetting KogamaSetting { get; }

        protected KogamaSettingValueWrapperBase(string key, KogamaSettingsCollectionBase parent) { }

        protected void KogamaSettingOnOnValueChange(IKogamaSetting obj) { }
        public override string ToString() { return default; }
    }
}
