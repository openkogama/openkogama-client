using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using UnityEngine;

namespace Assets.Scripts.WorldObjectTypes.Costume
{
    public static class CostumeData
    {
        private static readonly Dictionary<object, object> defaultItemValues = new Dictionary<object, object>
        {
            { "Name", "Box" },
            { "Health", 100f },
            { "MovementSpeed", 8f },
            { "PlayerInvisible", true },
            { "PlayersCanCollide", true },
            { "TrailEnabled", true },
            { "TrailLength", 1f },
            { "TrailColor", new float[] { 0f, 0.75f, 0.75f, 0.4f } }
        };
        private static readonly Dictionary<object, object> minValues = new Dictionary<object, object>
        {
            { "Health", 1f },
            { "MovementSpeed", 1f },
            { "TrailLength", 0.1f }
        };
        private static readonly Dictionary<object, object> maxValues = new Dictionary<object, object>
        {
            { "Health", 999f },
            { "MovementSpeed", 30f },
            { "TrailLength", 5f }
        };

        public abstract class Keys
        {
            public const string CubeModelId = "CubeModelId";
            public const string Name = "Name";
            public const string Health = "Health";
            public const string MovementSpeed = "MovementSpeed";
            public const string PlayerInvisible = "PlayerInvisible";
            public const string PlayersCanCollide = "PlayersCanCollide";
            public const string TrailEnabled = "TrailEnabled";
            public const string TrailLength = "TrailLength";
            public const string TrailColor = "TrailColor";

            protected Keys() { }
        }

        static CostumeData() { }

        public static Dictionary<object, object> DefaultData()
        {
            return new Dictionary<object, object>
            {
                { "itemData", DefaultItemData() },
                { "itemType", (int)AvatarItemType.Costume }
            };
        }

        public static Dictionary<object, object> DefaultItemData()
        {
            return new Dictionary<object, object>(defaultItemValues);
        }

        public static object DefaultValue(string key)
        {
            return defaultItemValues.GetValueOrDefault(key);
        }

        public static Color DefaultColor(string colorKey)
        {
            return defaultItemValues.GetColorOrDefault(colorKey);
        }

        public static float MinValue(string key)
        {
            return minValues.GetValueOrDefault(key, 0f);
        }

        public static float MaxValue(string key)
        {
            return maxValues.GetValueOrDefault(key, float.PositiveInfinity);
        }

        public static ValueTuple<float, float> MinMaxValue(string key)
        {
            float valueOrDefault = minValues.GetValueOrDefault(key, 0f);
            float valueOrDefault2 = maxValues.GetValueOrDefault(key, float.PositiveInfinity);
            return new ValueTuple<float, float>(valueOrDefault, valueOrDefault2);
        }

        public static ValueTuple<IntVector, IntVector> GetEditPoints()
        {
            return new ValueTuple<IntVector, IntVector>(new IntVector(-15, -4, -16), new IntVector(10, 22, 9));
        }
    }
}
