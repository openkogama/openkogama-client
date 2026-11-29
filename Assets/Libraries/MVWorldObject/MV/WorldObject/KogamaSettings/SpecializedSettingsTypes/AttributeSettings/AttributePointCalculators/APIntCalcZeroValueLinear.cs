using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.AttributeSettings.AttributePointCalculators
{
    public struct APIntCalcZeroValueLinear : IAttributePointIntCalculator
    {
        private readonly float exchangeRatePositive;
        private readonly float exchangeRateNegative;
        private int zeroValue;

        public APIntCalcZeroValueLinear(int zeroValue, float exchangeRate) : this() { }
        public APIntCalcZeroValueLinear(int zeroValue, float exchangeRatePositive, float exchangeRateNegative) : this() { }

        public int Calc(int i) { return default; }
        public override string ToString() { return default; }
    }
}
