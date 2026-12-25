using System;
using System.Collections.Generic;
using Assets.Scripts.WorldObjectTypes.EditablePickupItem;
using MV.Common;
using MV.WorldObject;
using UnityEngine;

namespace Assets.Scripts.WorldObjectTypes.CustomGun
{
    public static class CustomGunData
    {
        private static readonly Dictionary<object, object> defaultItemValues = new Dictionary<object, object>
        {
            { "Name", "Gun" },
            { "MaxAmmo", 20f },
            { "Damage", 15f },
            { "ImpulseStrength", 500f },
            { "RecoilStrength", 150f },
            { "AttackAnimationTime", 0.2f },
            { "AttackCooldown", 0.3f },
            { "Radius", 0f },
            { "FireSoundEffect", 1 },
            { "FireSoundEffectVolume", 1f },
            { "HitSoundEffect", 1 },
            { "HitSoundEffectVolume", 1f },
            { "MovementSpeedWhileHeld", 8f },
            { "FireMode", 0 },
            { "MuzzlePosition", new float[] { -0.5f, 3.5f, 5f } },
            { "MuzzleDirection", new float[] { 0f, 0f, 1f } },
            { "MuzzleFlareOnFire", true },
            { "MuzzleFlareSize", 10f },
            { "MuzzleFlareColor", new float[] { 1f, 1f, 0.7f, 0.4f } },
            { "ThirdPersonCamera", false },
            { "SmokeOnFire", true },
            { "ShotsPerBurst", 3f },
            { "BurstCooldownBetweenShots", 0.2f },
            { "ProjectilesPerShot", 1f },
            { "ChargeEnabled", false },
            { "ChargeTime", 1f },
            { "ChargeSoundEffect", 1 },
            { "ChargeSoundEffectVolume", 1f },
            { "ChargeParticlesEnabled", true },
            { "ChargeParticlesSize", 10f },
            { "ChargeParticlesColor", new float[] { 1f, 1f, 1f, 0.75f } },
            { "ChargeZoomEnabled", true },
            { "ChargeZoomAmmount", 30f },
            { "ChargeZoomTime", 1f },
            { "Range", 100f },
            { "ProjectileSpeed", 80f },
            { "ProjectileSize", 0.17f },
            { "ProjectileColor", new float[] { 1f, 1f, 0.65f, 1f } },
            { "ProjectileTrailColor", new float[] { 1f, 0.5f, 0.25f, 0.75f } },
            { "SparksOnHit", true },
            { "SparksSize", 1f },
            { "SparksColor", new float[] { 1f, 0.3f, 0f, 1f } }
        };
        private static readonly Dictionary<object, object> minValues = new Dictionary<object, object>
        {
            { "MaxAmmo", 0f },
            { "Damage", 0f },
            { "ImpulseStrength", 0f },
            { "RecoilStrength", 0f },
            { "AttackAnimationTime", 0.01f },
            { "AttackCooldown", 0.01f },
            { "Radius", 0f },
            { "FireSoundEffectVolume", 0f },
            { "HitSoundEffectVolume", 0f },
            { "MovementSpeedWhileHeld", 1f },
            { "MuzzleFlareSize", 0.1f },
            { "ShotsPerBurst", 2f },
            { "BurstCooldownBetweenShots", 0.03f },
            { "ProjectilesPerShot", 1f },
            { "ChargeTime", 0.01f },
            { "ChargeSoundEffectVolume", 0f },
            { "ChargeParticlesSize", 0f },
            { "ChargeZoomAmmount", 0f },
            { "ChargeZoomTime", 0.01f },
            { "Range", 1f },
            { "ProjectileSpeed", 1f },
            { "ProjectileSize", 0.05f },
            { "SparksSize", 0f }
        };
        private static readonly Dictionary<object, object> maxValues = new Dictionary<object, object>
        {
            { "MaxAmmo", 999f },
            { "Damage", 100f },
            { "ImpulseStrength", 999f },
            { "RecoilStrength", 400f },
            { "AttackAnimationTime", 2f },
            { "AttackCooldown", 5f },
            { "Radius", 0.5f },
            { "FireSoundEffectVolume", 1f },
            { "HitSoundEffectVolume", 1f },
            { "MovementSpeedWhileHeld", 16f },
            { "MuzzleFlareSize", 20f },
            { "ShotsPerBurst", 20f },
            { "BurstCooldownBetweenShots", 1f },
            { "ProjectilesPerShot", 10f },
            { "ChargeTime", 20f },
            { "ChargeSoundEffectVolume", 1f },
            { "ChargeParticlesSize", 20f },
            { "ChargeZoomAmmount", 59f },
            { "ChargeZoomTime", 5f },
            { "Range", 800f },
            { "ProjectileSpeed", 500f },
            { "ProjectileSize", 1f },
            { "SparksSize", 2f }
        };
        public static readonly string[] fireModes = new string[]
        {
            TM._("semi auto"),
            TM._("full auto"),
            TM._("burst")
        };
        public static readonly string[] fireSoundEffects = new string[]
        {
            TM._("none"),
            TM._("pistol"),
            TM._("small pistol"),
            TM._("silenced pistol"),
            TM._("revolver"),
            TM._("heavy revolver"),
            TM._("automatic rifle"),
            TM._("heavy automatic rifle"),
            TM._("machine gun"),
            TM._("heavy machine gun"),
            TM._("minigun"),
            TM._("smg"),
            TM._("heavy smg"),
            TM._("light smg"),
            TM._("small smg"),
            TM._("silenced smg"),
            TM._("bazooka"),
            TM._("shotgun"),
            TM._("rail gun"),
            TM._("flamethrower"),
            TM._("sniper"),
            TM._("laser gun"),
            TM._("blaster"),
            TM._("burst blaster"),
            TM._("heavy blaster"),
            TM._("plasma cannon"),
            TM._("musket"),
            TM._("cannon"),
            TM._("air cannon"),
            TM._("potato cannon"),
            TM._("spell wave"),
            TM._("spell flare"),
            TM._("spell burst"),
            TM._("spell rocket"),
            TM._("woosh"),
            TM._("spinning")
        };
        public static readonly string[] hitSoundEffects = new string[]
        {
            TM._("none"),
            TM._("bullet"),
            TM._("light bullet"),
            TM._("ricochet"),
            TM._("metal clash"),
            TM._("arrow"),
            TM._("slap"),
            TM._("bonk"),
            TM._("punch"),
            TM._("heavy thud"),
            TM._("explosion"),
            TM._("pop"),
            TM._("laser"),
            TM._("slash")
        };
        public static readonly string[] chargeSoundEffects = new string[]
        {
            TM._("none"),
            TM._("mini-gun"),
            TM._("electric"),
            TM._("railgun"),
            TM._("engine"),
            TM._("wind up toy"),
            TM._("oculus"),
            TM._("boiling"),
            TM._("sci-fi"),
            TM._("magical"),
            TM._("microwave"),
            TM._("screwdriver")
        };

        public enum FireMode
        {
            Semi = 0,
            Auto = 1,
            Burst = 2
        }

        public abstract class Keys : EditablePickupItemData.Keys
        {
            public const string MovementSpeedWhileHeld = "MovementSpeedWhileHeld";
            public const string FireMode = "FireMode";
            public const string MuzzlePosition = "MuzzlePosition";
            public const string MuzzleDirection = "MuzzleDirection";
            public const string MuzzleFlareOnFire = "MuzzleFlareOnFire";
            public const string MuzzleFlareSize = "MuzzleFlareSize";
            public const string MuzzleFlareColor = "MuzzleFlareColor";
            public const string ThirdPersonCamera = "ThirdPersonCamera";
            public const string SmokeOnFire = "SmokeOnFire";
            public const string ShotsPerBurst = "ShotsPerBurst";
            public const string BurstCooldownBetweenShots = "BurstCooldownBetweenShots";
            public const string ProjectilesPerShot = "ProjectilesPerShot";
            public const string ChargeEnabled = "ChargeEnabled";
            public const string ChargeTime = "ChargeTime";
            public const string ChargeSoundEffect = "ChargeSoundEffect";
            public const string ChargeSoundEffectVolume = "ChargeSoundEffectVolume";
            public const string ChargeParticlesEnabled = "ChargeParticlesEnabled";
            public const string ChargeParticlesSize = "ChargeParticlesSize";
            public const string ChargeParticlesColor = "ChargeParticlesColor";
            public const string ChargeZoomEnabled = "ChargeZoomEnabled";
            public const string ChargeZoomAmmount = "ChargeZoomAmmount";
            public const string ChargeZoomTime = "ChargeZoomTime";
            public const string ProjectileSpeed = "ProjectileSpeed";
            public const string ProjectileSize = "ProjectileSize";
            public const string ProjectileColor = "ProjectileColor";
            public const string ProjectileTrailColor = "ProjectileTrailColor";
            public const string SparksOnHit = "SparksOnHit";
            public const string SparksSize = "SparksSize";
            public const string SparksColor = "SparksColor";

            protected Keys() { }

            public static new List<string> GetKeys()
            {
                List<string> keys = EditablePickupItemData.Keys.GetKeys();
                keys.AddRange(new string[]
                {
                    MovementSpeedWhileHeld,
                    FireMode,
                    MuzzlePosition,
                    MuzzleDirection,
                    MuzzleFlareOnFire,
                    MuzzleFlareSize,
                    MuzzleFlareColor,
                    ThirdPersonCamera,
                    SmokeOnFire,
                    ShotsPerBurst,
                    BurstCooldownBetweenShots,
                    ProjectilesPerShot,
                    ChargeEnabled,
                    ChargeTime,
                    ChargeSoundEffect,
                    ChargeSoundEffectVolume,
                    ChargeParticlesEnabled,
                    ChargeParticlesSize,
                    ChargeParticlesColor,
                    ChargeZoomEnabled,
                    ChargeZoomAmmount,
                    ChargeZoomTime,
                    ProjectileSpeed,
                    ProjectileSize,
                    ProjectileColor,
                    ProjectileTrailColor,
                    SparksOnHit,
                    SparksSize,
                    SparksColor
                });
                return keys;
            }
        }

        public static Dictionary<object, object> DefaultData()
        {
            return new Dictionary<object, object>
            {
                { "itemData", DefaultItemData() },
                { "itemType", (int)AvatarItemType.CustomGun }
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

        public static Vector3 DefaultVector3(string vectorKey)
        {
            return defaultItemValues.GetVector3OrDefault(vectorKey);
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
            return new ValueTuple<IntVector, IntVector>(new IntVector(-9, -5, -10), new IntVector(8, 11, 30));
        }
    }
}
