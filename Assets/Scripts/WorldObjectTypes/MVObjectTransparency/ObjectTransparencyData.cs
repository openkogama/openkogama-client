using System;
using System.Collections.Generic;

namespace WorldObjectTypes.MVObjectTransparency
{
    public static class ObjectTransparencyData
    {
        public static readonly Dictionary<object, object> DefaultValues = new Dictionary<object, object>
        {
            { Keys.ShowOutline, true },
            { Keys.Alpha, 0.9f }
        };

        public static class Keys
        {
            public static string ShowOutline = "showOutline";
            public static string Alpha = "alpha";

            static Keys() { }
        }

        static ObjectTransparencyData() { }
    }
}
