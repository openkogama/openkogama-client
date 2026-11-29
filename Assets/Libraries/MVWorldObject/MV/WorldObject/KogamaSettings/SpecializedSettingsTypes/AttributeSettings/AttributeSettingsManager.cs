using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.Client;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes;
using MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.AttributeSettings.AttributePrototypeSettings;

namespace MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.AttributeSettings
{
    public class AttributeSettingsManager
    {
        private readonly SettingsManager settingsManager;
        private readonly AttributeSettingWoType attributeSettingWoType;
        private readonly Dictionary<object, object> woData;

        public KogamaSettingWrapperBase AvailableAttributeSettings { get => default; }
        public KogamaSettingWrapperBase Settings { get => default; }

        public AttributeSettingsManager(Dictionary<object, object> data, AttributeSettingWoType attributeSettingWoType, SettingsReporter settingsReporter) { }

        public void UpdateSetting(KogamaSettingValueWrapperBase attributeSetting) { }
        public void RemoveAvatarSetting(KogamaSettingValueWrapperBase attributeSetting) { }
        public void Submit() { }
    }
}
