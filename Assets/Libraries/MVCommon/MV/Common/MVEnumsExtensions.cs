using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    public static class MVEnumsExtensions
    {
        public static string ToTitle(this List<PlanetPermissionType> planetPermissionTypes)
        {
            if (planetPermissionTypes == null || planetPermissionTypes.Count == 0)
            {
                return "";
            }
            if (planetPermissionTypes.Contains(PlanetPermissionType.CanPublish))
            {
                return "Publisher";
            }
            if (planetPermissionTypes.Contains(PlanetPermissionType.CanEditWorld) && planetPermissionTypes.Contains(PlanetPermissionType.CanEditInventory))
            {
                return "Editor";
            }
            if (planetPermissionTypes.Contains(PlanetPermissionType.CanEditInventory))
            {
                return "Inventory manager";
            }
            if (planetPermissionTypes.Contains(PlanetPermissionType.CanEditWorld))
            {
                return "Builder";
            }
            if (planetPermissionTypes.Contains(PlanetPermissionType.CanManageUser))
            {
                return "User admin";
            }
            if (planetPermissionTypes.Contains(PlanetPermissionType.CanPlaytest))
            {
                return "Playtester";
            }
            if (planetPermissionTypes.Contains(PlanetPermissionType.CanSpectate))
            {
                return "Spectator";
            }
            return "";
        }
    }
}
