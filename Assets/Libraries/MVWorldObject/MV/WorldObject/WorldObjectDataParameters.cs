using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject
{
    public enum WorldObjectDataParameters : byte
    {
        Id = 0,
        GroudId = 1,
        ItemId = 2,
        WorldObjectType = 3,
        Position = 4,
        Rotation = 5,
        Scale = 6,
        Data = 7,
        RuntimeData = 8,
        OwnerActorNumber = 9,
        PreviewOwnerProfileId = 10
    }
}
