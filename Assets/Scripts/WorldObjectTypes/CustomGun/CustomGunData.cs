using System;
using System.Collections.Generic;
using Assets.Scripts.WorldObjectTypes.EditablePickupItem;
using MV.WorldObject;
using UnityEngine;

namespace Assets.Scripts.WorldObjectTypes.CustomGun
{
    public static class CustomGunData
    {
        private static readonly Dictionary<object, object> defaultItemValues;
        private static readonly Dictionary<object, object> minValues;
        private static readonly Dictionary<object, object> maxValues;
        public static readonly string[] fireModes;
        public static readonly string[] fireSoundEffects;
        public static readonly string[] hitSoundEffects;
        public static readonly string[] chargeSoundEffects;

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

            public static new List<string> GetKeys() { return default; }
        }

        static CustomGunData() { }

        public static Dictionary<object, object> DefaultData() { return default; }

        public static Dictionary<object, object> DefaultItemData()
        {
            return new Dictionary<object, object>(defaultItemValues);
        }

        public static object DefaultValue(string key) { return default; }
        public static Color DefaultColor(string colorKey) { return default; }
        public static Vector3 DefaultVector3(string vectorKey) { return default; }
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
            return new ValueTuple<IntVector, IntVector>(new IntVector(-9, -5, -10), new IntVector(8, 11, 30));
        }
    }
}
