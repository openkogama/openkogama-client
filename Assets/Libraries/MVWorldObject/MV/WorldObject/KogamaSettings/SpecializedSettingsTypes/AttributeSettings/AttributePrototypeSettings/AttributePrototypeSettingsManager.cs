using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes;

namespace MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.AttributeSettings.AttributePrototypeSettings
{
    public static class AttributePrototypeSettingsManager
    {
        private static readonly Dictionary<AttributeSettingWoType, KogamaSettingWrapperBase> attributeSettingRoots;

        static AttributePrototypeSettingsManager() { }

        public static KogamaSettingWrapperBase GetRoot(AttributeSettingWoType attributeSettingWoType) { return default; }
        private static KogamaSettingWrapperBase CreateAvatarPrototypes() { return default; }
        private static KogamaSettingWrapperBase CreateHoverCraftPrototypes() { return default; }
    }
}
