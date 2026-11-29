using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    public static class CommonUtils
    {
        public static void PartialUpdateHashtable(Dictionary<object, object> target, Dictionary<object, object> source) { }
        public static void PartialRemoveFromHashtable(Dictionary<object, object> target, Dictionary<object, object> source) { }
        public static bool PruneEmptyDictionaries(Dictionary<object, object> target) { return default; }
        public static void PartialRemoveFromHashtable(Dictionary<object, object> target, Dictionary<object, object> source, bool acceptMissingValuesInTarget) { }
    }
}
