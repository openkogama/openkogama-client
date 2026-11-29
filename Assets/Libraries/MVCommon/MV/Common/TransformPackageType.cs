using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    public enum TransformPackageType : byte
    {
        Teleport = 0,
        Interpolate = 1,
        Stop = 2
    }
}
