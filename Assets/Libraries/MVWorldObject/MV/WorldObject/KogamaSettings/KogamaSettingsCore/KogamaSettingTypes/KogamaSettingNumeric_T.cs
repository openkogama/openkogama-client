using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.AntiCheat;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore;

namespace MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes
{
    public class KogamaSettingNumeric<T> : KogamaSettingBase
        where T : IComparable<T>
    {
        public readonly RangeValidator<T> RangeValidator;

        public override KogamaSettingValueType KogamaSettingValueType { get => default; }
        public T NumericValue { get => default; set { } }

        public KogamaSettingNumeric(T value, T min, T max) { }

        public override string ToString() { return default; }
    }
}
