using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.AttributeSettings.AttributeSettingTypes
{
    [Flags]
    public enum AttributeSettingsExclusivityFlag
    {
        None = 0,
        Dodge = 1,
        Jump = 2,
        Run = 4
    }
}
