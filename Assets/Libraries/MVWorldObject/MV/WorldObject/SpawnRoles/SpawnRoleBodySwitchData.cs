using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.SpawnRoles
{
    public class SpawnRoleBodySwitchData
    {
        public int deletedBodyWoId;
        public int addedBodyWoId;
        public int deletedProtoBodyWoId;
        public int addedProtoBodyWoId;
        public int spawnRoleCreatorWoId;

        public SpawnRoleBodySwitchData() { }
    }
}
