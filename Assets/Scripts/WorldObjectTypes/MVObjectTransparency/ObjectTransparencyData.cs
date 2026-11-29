using System;
using System.Collections.Generic;

namespace WorldObjectTypes.MVObjectTransparency
{
    public static class ObjectTransparencyData
    {
        public static readonly Dictionary<object, object> DefaultValues;

        public static class Keys
        {
            public static string ShowOutline;
            public static string Alpha;

            static Keys() { }
        }

        static ObjectTransparencyData() { }
    }
}
