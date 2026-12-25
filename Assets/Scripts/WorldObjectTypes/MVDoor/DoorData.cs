using System;
using System.Collections.Generic;
using Assets.Scripts.Tools;
using MV.WorldObject;
using UnityEngine;

namespace Assets.Scripts.WorldObjectTypes.MVDoor
{
    public static class DoorData
    {
        public static Dictionary<DoorType, Dictionary<object, object>> defaultValues = new Dictionary<DoorType, Dictionary<object, object>>
        {
            {
                DoorType.Door,
                new Dictionary<object, object>
                {
                    { Keys.Name, "Door" },
                    { Keys.BeginOpen, false },
                    { Keys.PlayersCanOpen, true },
                    { Keys.ReverseOpenDirection, false },
                    { Keys.OpenValue, 90f },
                    { Keys.CloseValue, 0f },
                    { Keys.ToggleTime, 0.5f },
                    { Keys.DoorType, DoorType.Door },
                    { Keys.DocType, MVWorldObjectDocumentationType.Door }
                }
            },
            {
                DoorType.SlidingDoor,
                new Dictionary<object, object>
                {
                    { Keys.Name, "Sliding Door" },
                    { Keys.BeginOpen, false },
                    { Keys.PlayersCanOpen, true },
                    { Keys.ReverseOpenDirection, false },
                    { Keys.OpenValue, -5f },
                    { Keys.CloseValue, -1.5f },
                    { Keys.ToggleTime, 0.2f },
                    { Keys.DoorType, DoorType.SlidingDoor },
                    { Keys.DocType, MVWorldObjectDocumentationType.SlidingDoor }
                }
            },
            {
                DoorType.TrapDoor,
                new Dictionary<object, object>
                {
                    { Keys.Name, "Trap Door" },
                    { Keys.BeginOpen, false },
                    { Keys.PlayersCanOpen, true },
                    { Keys.ReverseOpenDirection, false },
                    { Keys.OpenValue, -90f },
                    { Keys.CloseValue, 0f },
                    { Keys.ToggleTime, 0.2f },
                    { Keys.DoorType, DoorType.TrapDoor },
                    { Keys.DocType, MVWorldObjectDocumentationType.TrapDoor }
                }
            }
        };

        public static class Keys
        {
            public static string Name = "Name";
            public static string BeginOpen = "BeginOpen";
            public static string PlayersCanOpen = "PlayersCanOpen";
            public static string ReverseOpenDirection = "ReverseOpenDirection";
            public static string OpenValue = "OpenAt";
            public static string CloseValue = "CloseAt";
            public static string ToggleTime = "ToggleTime";
            public static string DoorType = "DoorType";
            public static string DocType = "DocType";
            public static string IsOpen = "IsOpen";
        }

        public static object DefaultValue(DoorType doorType, string key)
        {
            object value;
            if (!defaultValues[doorType].TryGetValue(key, out value))
            {
                Debug.LogError("Key " + key + " is not a valid key for door data");
                return null;
            }
            return value;
        }

        public static Dictionary<object, object> DefaultData(DoorType doorType)
        {
            return new Dictionary<object, object>(defaultValues[doorType]);
        }

        public static ValueTuple<IntVector, IntVector> GetEditPoints(DoorType doorType)
        {
            switch (doorType)
            {
                case DoorType.Door:
                case DoorType.SlidingDoor:
                    return new ValueTuple<IntVector, IntVector>(new IntVector(-7, 0, -3), new IntVector(23, 23, 2));
                case DoorType.TrapDoor:
                    return new ValueTuple<IntVector, IntVector>(new IntVector(-7, 0, -7), new IntVector(23, 5, 8));
                default:
                    Debug.LogError($"doorType: {doorType} has no case for edit points");
                    return new ValueTuple<IntVector, IntVector>(new IntVector(0, 0, 0), new IntVector(1, 1, 1));
            }
        }

        public static Enums.Vector3Axis GetDoorAxis(DoorType doorType)
        {
            switch (doorType)
            {
                case DoorType.Door:
                    return Enums.Vector3Axis.Y;
                case DoorType.SlidingDoor:
                    return Enums.Vector3Axis.X;
                case DoorType.TrapDoor:
                    return Enums.Vector3Axis.Z;
                default:
                    Debug.LogError($"doorType: {doorType} has no case for door axis");
                    return Enums.Vector3Axis.X;
            }
        }

        public static Vector3 GetCubeModelLocalPosition(DoorType doorType, Transform animationRoot)
        {
            switch (doorType)
            {
                case DoorType.Door:
                case DoorType.SlidingDoor:
                    return new Vector3(2f, 0.0625f, 0.1875f);
                case DoorType.TrapDoor:
                    return new Vector3(3.75f, -0.25f, 0.25f);
                default:
                    Debug.LogError($"doorType: {doorType} has no case for local position");
                    return Vector3.zero;
            }
        }

        public static bool IsSliding(DoorType doorType)
        {
            return doorType == DoorType.SlidingDoor;
        }
    }
}
