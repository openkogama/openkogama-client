using System;
using System.Collections.Generic;
using Assets.Scripts.WorldObjectTypes.EditablePickupItem;
using MV.Common;
using MV.WorldObject;
using UnityEngine;

namespace Assets.Scripts.WorldObjectTypes.MeleeWeapon
{
    public static class MeleeWeaponData
    {
        private static readonly Dictionary<object, object> defaultItemValues = new Dictionary<object, object>
        {
            { "Name", "Sword" },
            { "Damage", 15f },
            { "ImpulseStrength", 500f },
            { "RecoilStrength", 0f },
            { "AttackAnimationTime", 0.2f },
            { "AttackCooldown", 0.3f },
            { "Range", 4f },
            { "Radius", 1f },
            { "FireSoundEffect", 1 },
            { "HitSoundEffect", 1 },
            { "TrailColor", new float[] { 0f, 0.75f, 0.75f, 0.25f } },
            { "HitEffectColor", new float[] { 1f, 0.4f, 0f, 0.3f } }
        };
        private static readonly Dictionary<object, object> minValues = new Dictionary<object, object>
        {
            { "Damage", 0f },
            { "ImpulseStrength", 0f },
            { "RecoilStrength", 0f },
            { "AttackAnimationTime", 0.1f },
            { "AttackCooldown", 0.3f },
            { "Range", 1f }
        };
        private static readonly Dictionary<object, object> maxValues = new Dictionary<object, object>
        {
            { "Damage", 100f },
            { "ImpulseStrength", 999f },
            { "RecoilStrength", 999f },
            { "AttackAnimationTime", 4f },
            { "AttackCooldown", 4f },
            { "Range", 10f }
        };
        public static readonly string[] fireSoundEffects = new string[]
        {
            TM._("none"),
            TM._("sword swing"),
            TM._("laser swing"),
            TM._("woosh"),
            TM._("shotgun")
        };
        public static readonly string[] hitSoundEffects = new string[]
        {
            TM._("none"),
            TM._("slash"),
            TM._("metal clash"),
            TM._("laser"),
            TM._("slap"),
            TM._("bonk"),
            TM._("punch"),
            TM._("heavy thud"),
            TM._("explosion")
        };

        public abstract class Keys : EditablePickupItemData.Keys
        {
            public const string TrailColor = "TrailColor";
            public const string HitEffectColor = "HitEffectColor";

            protected Keys() { }
        }

        static MeleeWeaponData() { }

        public static Dictionary<object, object> DefaultData()
        {
            return new Dictionary<object, object>
            {
                { "itemData", DefaultItemData() },
                { "itemType", (int)AvatarItemType.MeleeWeapon }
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
            return new ValueTuple<IntVector, IntVector>(new IntVector(-4, -4, -2), new IntVector(5, 16, 7));
        }

        public static bool IsLegacySword(int itemId)
        {
            switch (MVGameControllerBase.Game.Region)
            {
            case Region.www:
                return itemId == 10357;
            case Region.friends:
                return itemId == 7540;
            default:
                return itemId == 7;
            }
        }
    }
}
