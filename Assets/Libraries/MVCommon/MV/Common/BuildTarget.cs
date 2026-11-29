using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    public enum BuildTarget : byte
    {
        StandAlone = 1,
        WebGL = 2,
        Android = 3,
        IOS = 4
    }
}
