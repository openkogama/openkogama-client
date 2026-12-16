using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.Common;
using MV.WorldObject;
using UnityEngine;

namespace MV.WorldObject.RuntimeEvents
{
    public class ExplosionEvent : RuntimeEvent
    {
        private static Dictionary<RuntimeEventType, ExplosionValues> explosionValues = new Dictionary<RuntimeEventType, ExplosionValues>
    {
        {
            RuntimeEventType.Bazooka,
            new ExplosionValues(3f, 100f, DamageFallOffType.Linear)
        },
        {
            RuntimeEventType.AvatarImpact25,
            new ExplosionValues(0.5f, 25.1f, DamageFallOffType.Linear)
        },
        {
            RuntimeEventType.AvatarImpact50,
            new ExplosionValues(0.6f, 50.1f, DamageFallOffType.Linear)
        },
        {
            RuntimeEventType.AvatarImpact75,
            new ExplosionValues(0.7f, 75.1f, DamageFallOffType.Linear)
        },
        {
            RuntimeEventType.VehicleImpact25,
            new ExplosionValues(1f, 25.1f, DamageFallOffType.Linear)
        },
        {
            RuntimeEventType.VehicleImpact50,
            new ExplosionValues(1.2f, 50.1f, DamageFallOffType.Linear)
        },
        {
            RuntimeEventType.VehicleImpact75,
            new ExplosionValues(1.4f, 75.1f, DamageFallOffType.Linear)
        },
        {
            RuntimeEventType.MeleeWeaponTerrainDestroy,
            new ExplosionValues(0.3f, 100f, DamageFallOffType.Linear)
        },
        {
            RuntimeEventType.ImpulseGunImpact,
            new ExplosionValues(1.5f, 100f, DamageFallOffType.NoFallOff)
        }
    };

        public ExplosionValues ExplosionValuesStruct => explosionValues[RuntimeEventType];

        public override byte[] Data
        {
            get
            {
                BytePacker bytePacker = new BytePacker();
                bytePacker.Write((byte)RuntimeEventType);
                bytePacker.Write(position.x);
                bytePacker.Write(position.y);
                bytePacker.Write(position.z);
                return bytePacker.ToArray();
            }
        }

        public struct ExplosionValues
        {
            private readonly float radius;
            private readonly float centerDamage;
            private readonly DamageFallOffType damageFallOffType;

            public float Radius => radius;
            public float CenterDamage => centerDamage;
            public DamageFallOffType DamageFallOffType => damageFallOffType;

            public ExplosionValues(float radius, float centerDamage, DamageFallOffType damageFallOffType)
            {
                this.radius = radius;
                this.centerDamage = centerDamage;
                this.damageFallOffType = damageFallOffType;
            }
        }

        public ExplosionEvent(RuntimeEventType runtimeEventType, BytePacker bytePacker)
        {
            RuntimeEventType = runtimeEventType;
            short x = bytePacker.ReadInt16();
            short y = bytePacker.ReadInt16();
            short z = bytePacker.ReadInt16();
            position = new IntVector(x, y, z);
        }

        public ExplosionEvent(RuntimeEventType runtimeEventType, Vector3 worldPosition, Vector3 normal)
        {
            RuntimeEventType = runtimeEventType;
            position = CubeMathFunctions.WorldPosToFineGrainedLocalPos(worldPosition, normal);
        }

        public ExplosionEvent(RuntimeEventType runtimeEventType, Vector3 worldPosition)
        {
            RuntimeEventType = runtimeEventType;
            position = CubeMathFunctions.WorldPosToFineGrainedLocalPos(worldPosition);
        }

        static ExplosionEvent() { }

        public static ExplosionValues GetExplosionValuesStruct(RuntimeEventType runtimeEventType)
        {
            return explosionValues[runtimeEventType];
        }

        public override string ToString()
        {
            return $"RuntimeEventType: {RuntimeEventType}, Position: {position}";
        }
    }
}
