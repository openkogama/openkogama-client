using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes;

namespace MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.AttributeSettings.AttributeSettingTypes
{
    public class AttributeSettingBool : KogamaSettingBoolBase, IAttributeSetting
    {
        public readonly int AttributePointsValue;

        public int AttributeValue { get => default; }
        public AttributeSettingsExclusivityFlag ExclusivityFlag { get; private set; }

        private AttributeSettingBool(string key, bool value, int attributePointsValue, KogamaSettingsCollectionBase kogamaSettingsCollection) : base(default(string), default(bool), default(KogamaSettingsCollectionBase)) { }
        public AttributeSettingBool(string key, bool value, int attributePointsValue, AttributeSettingsExclusivityFlag attributeSettingsExclusivityFlag, KogamaSettingsCollectionBase kogamaSettingsCollection) : base(default(string), default(bool), default(KogamaSettingsCollectionBase)) { }

        public override string ToString() { return default; }
    }
}
