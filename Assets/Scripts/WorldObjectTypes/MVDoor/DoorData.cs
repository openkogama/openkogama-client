using System;
using System.Collections.Generic;
using Assets.Scripts.Tools;
using MV.WorldObject;
using UnityEngine;

namespace Assets.Scripts.WorldObjectTypes.MVDoor
{
    public static class DoorData
    {
        public static Dictionary<DoorType, Dictionary<object, object>> defaultValues;

        public static class Keys
        {
            public static string Name;
            public static string BeginOpen;
            public static string PlayersCanOpen;
            public static string ReverseOpenDirection;
            public static string OpenValue;
            public static string CloseValue;
            public static string ToggleTime;
            public static string DoorType;
            public static string DocType;
            public static string IsOpen;

            static Keys() { }
        }

        static DoorData() { }

        public static object DefaultValue(DoorType doorType, string key) { return default; }
        public static Dictionary<object, object> DefaultData(DoorType doorType) { return default; }
        public static ValueTuple<IntVector, IntVector> GetEditPoints(DoorType doorType) { return default; }
        public static Enums.Vector3Axis GetDoorAxis(DoorType doorType) { return default; }
        public static Vector3 GetCubeModelLocalPosition(DoorType doorType, Transform animationRoot) { return default; }

        public static bool IsSliding(DoorType doorType)
        {
            return doorType == DoorType.SlidingDoor;
        }
    }
}
