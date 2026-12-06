using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.BytePackerFunctions;

namespace MV.WorldObject
{
    public static class KogamaDataHandlerWrapper
    {
        public static Dictionary<object, object> GetDataParameters(int serializeVersion, BytePacker bp, KogamaDataType kogamaDataType, bool readRuntimeData)
        {
            if (serializeVersion == 11)
            {
                return BytePackerFunctionsVersion11.GetDataParameters(bp, kogamaDataType, readRuntimeData);
            }
            return null;
        }
    }
}
