using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject
{
    [Flags]
    public enum FaceFlags : byte
    {
        Top = 1,
        Bottom = 2,
        Front = 4,
        Back = 8,
        Left = 16,
        Right = 32
    }
}
