using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.SpawnRoles
{
    public class SpawnRolesRuntimeData
    {
        public int activeSpawnRole;
        public HashSet<int> spawnRoleAvatarIds;

        public SpawnRolesRuntimeData() { }
        public SpawnRolesRuntimeData(int activeSpawnRole, HashSet<int> spawnRoleAvatarIds) { }

        public void AddSpawnRole(int id) { }
        public void SetActiveSpawnRole(int id) { }
        public void RemoveSpawnRole(int id) { }
        public override string ToString() { return default; }
    }
}
