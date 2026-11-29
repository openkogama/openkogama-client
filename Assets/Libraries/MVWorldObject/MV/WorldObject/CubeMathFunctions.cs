using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using UnityEngine;

namespace MV.WorldObject
{
    public static class CubeMathFunctions
    {
        public static IntVector LocalPosToLocalIntVector(Vector3 localPos) { return default; }
        public static Vector3 LocalIntVectorToLocalPos(IntVector localIntVector) { return default; }
        public static IntVector WorldPosToFineGrainedLocalPos(Vector3 worldPos) { return default; }
        public static IntVector WorldPosToFineGrainedLocalPos(Vector3 worldPos, Vector3 normal) { return default; }
        public static Vector3 FineGrainedLocalPosToWorldPos(IntVector intVector) { return default; }
        public static Vector3 FineGrainedLocalPosToTerrainLocalPos(IntVector intVector) { return default; }
        public static IntVector FromLocalPosToLocalPos(IntVector fineGrainedPosition, ICubeModel terrainWorldObject, ICubeModel fineGrainedTerrainWorldObject) { return default; }
    }
}
