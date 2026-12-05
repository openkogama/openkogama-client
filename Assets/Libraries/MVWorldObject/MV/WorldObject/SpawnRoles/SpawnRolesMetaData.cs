using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.SpawnRoles
{
    public class SpawnRolesMetaData
    {
        public Dictionary<DefaultSpawnRoleType, int> spawnRolesDefaultTypeWoIDMap = new Dictionary<DefaultSpawnRoleType, int>();

        public SpawnRolesMetaData() { }
    }
}
