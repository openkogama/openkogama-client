using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject;

namespace MV.WorldObject.BytePackerFunctions
{
    public static class BytePackerFunctionsVersion11
    {
        public static Dictionary<object, object> GetDataParameters(BytePacker bp, KogamaDataType kogamaDataType, bool readRuntimeData) { return default; }
        private static Dictionary<object, object> GetPrototypeDataParameters(BytePacker bp) { return default; }
        private static Dictionary<object, object> GetWorldObjectDataParameters(BytePacker bp, bool readRuntimeData) { return default; }
        private static void ReadWorldObjectOwnerState(BytePacker bp, Dictionary<object, object> worldObjectData) { }
        private static Dictionary<object, object> GetLinkDataParameters(BytePacker bp) { return default; }
        private static Dictionary<object, object> GetObjectLinkDataParameters(BytePacker bp) { return default; }
        private static void GetHashTableFromBytePacker(BytePacker bp, Dictionary<object, object> data, int numNameValuePairs) { }
    }
}
