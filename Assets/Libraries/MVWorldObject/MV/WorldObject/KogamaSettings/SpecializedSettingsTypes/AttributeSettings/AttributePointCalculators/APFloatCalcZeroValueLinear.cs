using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.AttributeSettings.AttributePointCalculators
{
    public struct APFloatCalcZeroValueLinear : IAttributePointFloatCalculator
    {
        private readonly float exchangeRatePositive;
        private readonly float exchangeRateNegative;
        private readonly float zeroValue;

        public APFloatCalcZeroValueLinear(float zeroValue, float exchangeRatePositive, float exchangeRateNegative) : this() { }

        public int Calc(float i) { return default; }
        public override string ToString() { return default; }
    }
}
