using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes;
using MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.AttributeSettings.AttributePointCalculators;

namespace MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.AttributeSettings.AttributeSettingTypes
{
    public class AttributeSettingInt : KogamaSettingNumericBase<int>, IAttributeSetting
    {
        public readonly IAttributePointIntCalculator Calculator;

        public int AttributeValue { get => default; }
        public AttributeSettingsExclusivityFlag ExclusivityFlag { get; private set; }

        private AttributeSettingInt(string key, int value, int min, int max, IAttributePointIntCalculator calculator, KogamaSettingsCollectionBase parent) : base(default(string), default(int), default(int), default(int), default(KogamaSettingsCollectionBase)) { }
        public AttributeSettingInt(string key, int value, int min, int max, IAttributePointIntCalculator calculator, AttributeSettingsExclusivityFlag attributeSettingsExclusivityFlag, KogamaSettingsCollectionBase parent) : base(default(string), default(int), default(int), default(int), default(KogamaSettingsCollectionBase)) { }

        public override string ToString() { return default; }
    }
}
