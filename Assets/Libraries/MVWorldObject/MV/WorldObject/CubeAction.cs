using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject
{
    public enum CubeAction : byte
    {
        Deleted = 0,
        CornersChanged = 1,
        Added = 2,
        FaceChanged = 3,
        CornersChangedDone = 4
    }
}
