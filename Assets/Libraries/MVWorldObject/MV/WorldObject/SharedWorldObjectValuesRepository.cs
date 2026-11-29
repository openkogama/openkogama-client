using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject
{
    public static class SharedWorldObjectValuesRepository
    {
        private static Dictionary<WorldObjectType, Dictionary<object, object>> values;

        static SharedWorldObjectValuesRepository() { }

        public static Dictionary<object, object> GetValues(WorldObjectType worldObjectType) { return default; }
        private static Dictionary<object, object> AdvancedGhostData() { return default; }
        private static Dictionary<object, object> SentryGun() { return default; }
    }
}
