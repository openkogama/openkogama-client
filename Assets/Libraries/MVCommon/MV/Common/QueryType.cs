using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    public enum QueryType : byte
    {
        GameWorld = 0,
        Item = 1,
        AddToGameWorld = 2,
        AccessoryUserData = 3,
        Bodies = 4
    }
}
