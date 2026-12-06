using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.WorldObjects.Spawner
{
    public static class CanSpawnChecker
    {
        public static bool Check(int diff, int respawnInterval, int takenCounter, int respawnCount)
        {
            if (diff <= respawnInterval)
            {
                return false;
            }
            if (respawnCount < 0)
            {
                return true;
            }
            return takenCounter < respawnCount;
        }
    }
}
