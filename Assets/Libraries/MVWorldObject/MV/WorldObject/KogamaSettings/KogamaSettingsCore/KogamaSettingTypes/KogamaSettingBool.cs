using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore;

namespace MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes
{
    public class KogamaSettingBool : KogamaSettingBase
    {
        public bool ValueBool { get => default; set { } }
        public override KogamaSettingValueType KogamaSettingValueType { get => default; }

        public KogamaSettingBool(bool value) { }

        public override string ToString() { return default; }
    }
}
