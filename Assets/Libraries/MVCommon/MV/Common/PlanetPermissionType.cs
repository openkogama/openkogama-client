using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    public enum PlanetPermissionType : byte
    {
        CanEditPhoto = 14,
        CanEditSettings = 15,
        CanSpectate = 16,
        CanPlaytest = 17,
        CanEditWorld = 18,
        CanEditInventory = 19,
        CanPublish = 20,
        CanManageUser = 22
    }
}
