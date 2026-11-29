using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.KogamaSettings.KogamaSettingsCore
{
    public abstract class KogamaSettingBase : IKogamaSetting
    {
        private object value;

        public object Value { get => default; set { } }
        public abstract KogamaSettingValueType KogamaSettingValueType { get; }

        public event Action<IKogamaSetting> OnValueChange;

        protected KogamaSettingBase() { }
    }
}
