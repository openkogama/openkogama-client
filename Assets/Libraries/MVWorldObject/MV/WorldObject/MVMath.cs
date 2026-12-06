using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject
{
    public static class MVMath
    {
        public static bool ValidateFloat(float validateFloat)
        {
            if (float.IsInfinity(validateFloat) || float.IsNaN(validateFloat))
            {
                return false;
            }
            return true;
        }

        public static float TryValidateFloat(float f)
        {
            if (float.IsInfinity(f) || float.IsNaN(f))
            {
                throw new InvalidFloatException();
            }
            return f;
        }
    }
}
