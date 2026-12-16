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
