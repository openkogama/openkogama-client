using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes;

namespace MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.AttributeSettings.AttributeSettingTypes
{
    public class AttributeSettingEnum : KogamaSettingEnumBase, IAttributeSetting
    {
        public readonly Dictionary<int, int> valueAttributeValueMap;

        public AttributeSettingsExclusivityFlag ExclusivityFlag { get; private set; }
        public int AttributeValue { get => default; }

        private AttributeSettingEnum(string key, int value, Dictionary<int, int> valueAttributeValueMap, int min, int max, KogamaSettingsCollectionBase parent) { }
        public AttributeSettingEnum(string key, int value, Dictionary<int, int> valueAttributeValueMap, int min, int max, AttributeSettingsExclusivityFlag attributeSettingsExclusivityFlag, KogamaSettingsCollectionBase parent) { }

        public override string ToString() { return default; }
    }
}
