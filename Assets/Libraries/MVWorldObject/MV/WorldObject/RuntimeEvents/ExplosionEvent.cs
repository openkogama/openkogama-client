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
        private static Dictionary<RuntimeEventType, ExplosionValues> explosionValues;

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
