using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.AttributeSettings.AttributePointCalculators
{
    public struct APIntCalcLinear : IAttributePointIntCalculator
    {
        private float exchangeRate;

        public APIntCalcLinear(float exchangeRate) : this() { }

        public int Calc(int i) { return default; }
        public override string ToString() { return default; }
    }
}
