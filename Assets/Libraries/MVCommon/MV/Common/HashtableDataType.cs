using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    public enum HashtableDataType : byte
    {
        Int32 = 0,
        Int32Array = 1,
        Single = 2,
        SingleArray = 3,
        Int32HashtableKeysOnly = 4,
        Bool = 5,
        BoolArray = 6,
        String = 7,
        Hashtable = 8,
        Byte = 9,
        Int64 = 10,
        Int64Array = 11
    }
}
