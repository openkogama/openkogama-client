using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    public enum PlanetOwnershipType : byte
    {
        None = 0,
        Editor = 1,
        Owner = 2,
        Playtester = 3,
        Pending = 4,
        Spectator = 5
    }
}
