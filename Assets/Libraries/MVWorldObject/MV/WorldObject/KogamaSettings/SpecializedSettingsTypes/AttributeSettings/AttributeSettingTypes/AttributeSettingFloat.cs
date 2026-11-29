using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes;
using MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.AttributeSettings.AttributePointCalculators;

namespace MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.AttributeSettings.AttributeSettingTypes
{
    public class AttributeSettingFloat : KogamaSettingNumericBase<float>, IAttributeSetting
    {
        public readonly IAttributePointFloatCalculator Calculator;

        public int AttributeValue { get => default; }
        public AttributeSettingsExclusivityFlag ExclusivityFlag { get; private set; }

        private AttributeSettingFloat(string key, float value, float min, float max, IAttributePointFloatCalculator calculator, KogamaSettingsCollectionBase parent) : base(default(string), default(float), default(float), default(float), default(KogamaSettingsCollectionBase)) { }
        public AttributeSettingFloat(string key, float value, float min, float max, IAttributePointFloatCalculator calculator, AttributeSettingsExclusivityFlag attributeSettingsExclusivityFlag, KogamaSettingsCollectionBase parent) : base(default(string), default(float), default(float), default(float), default(KogamaSettingsCollectionBase)) { }

        public override string ToString() { return default; }
    }
}
