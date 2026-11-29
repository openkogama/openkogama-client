using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.AntiCheat;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore;

namespace MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes
{
    public class KogamaSettingEnum : KogamaSettingBase
    {
        public readonly RangeValidator<int> RangeValidator;

        public override KogamaSettingValueType KogamaSettingValueType { get => default; }
        public int EnumValue { get => default; set { } }

        public KogamaSettingEnum(int value, int min, int max) { }

        public override string ToString() { return default; }
    }
}
