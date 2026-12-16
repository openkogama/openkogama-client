using System;
using System.Collections.Generic;
using Assets.Scripts.WorldObjectTypes.EditablePickupItem;
using MV.WorldObject;
using UnityEngine;

namespace Assets.Scripts.WorldObjectTypes.MeleeWeapon
{
    public static class MeleeWeaponData
    {
        private static readonly Dictionary<object, object> defaultItemValues;
        private static readonly Dictionary<object, object> minValues;
        private static readonly Dictionary<object, object> maxValues;
        public static readonly string[] fireSoundEffects;
        public static readonly string[] hitSoundEffects;

        public abstract class Keys : EditablePickupItemData.Keys
        {
            public const string TrailColor = "TrailColor";
            public const string HitEffectColor = "HitEffectColor";

            protected Keys() { }
        }

        static MeleeWeaponData() { }

        public static Dictionary<object, object> DefaultData() { return default; }

        public static Dictionary<object, object> DefaultItemData()
        {
            return new Dictionary<object, object>(defaultItemValues);
        }

        public static object DefaultValue(string key) { return default; }
        public static Color DefaultColor(string colorKey) { return default; }
        public static float MinValue(string key) { return default; }
        public static float MaxValue(string key) { return default; }

        public static ValueTuple<float, float> MinMaxValue(string key)
        {
            float valueOrDefault = minValues.GetValueOrDefault(key, 0f);
            float valueOrDefault2 = maxValues.GetValueOrDefault(key, float.PositiveInfinity);
            return new ValueTuple<float, float>(valueOrDefault, valueOrDefault2);
        }

        public static ValueTuple<IntVector, IntVector> GetEditPoints()
        {
            return new ValueTuple<IntVector, IntVector>(new IntVector(-4, -4, -2), new IntVector(5, 16, 7));
        }

        public static bool IsLegacySword(int itemId) { return default; }
    }
}
