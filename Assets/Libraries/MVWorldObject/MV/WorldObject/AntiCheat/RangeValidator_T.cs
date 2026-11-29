using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.AntiCheat
{
    public class RangeValidator<T>
        where T : IComparable<T>
    {
        public T min;
        public T max;

        public RangeValidator() { }
        public RangeValidator(T min, T max) { }

        public T Validate(T value, bool fixIfInValid) { return default; }
        public override string ToString() { return default; }
    }
}
