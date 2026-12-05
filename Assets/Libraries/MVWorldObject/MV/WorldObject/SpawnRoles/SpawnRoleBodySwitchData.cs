using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.SpawnRoles
{
    public class SpawnRoleBodySwitchData
    {
        public int deletedBodyWoId = -1;
        public int addedBodyWoId = -1;
        public int deletedProtoBodyWoId = -1;
        public int addedProtoBodyWoId = -1;
        public int spawnRoleCreatorWoId = -1;

        public SpawnRoleBodySwitchData() { }
    }
}
