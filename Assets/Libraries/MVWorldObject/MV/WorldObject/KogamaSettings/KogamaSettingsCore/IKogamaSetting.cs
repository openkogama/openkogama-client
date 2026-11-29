using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.KogamaSettings.KogamaSettingsCore
{
    public interface IKogamaSetting
    {
        object Value { get; set; }
        KogamaSettingValueType KogamaSettingValueType { get; }
    }
}
