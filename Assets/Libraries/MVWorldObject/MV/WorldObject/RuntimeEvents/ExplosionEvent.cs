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

        public ExplosionValues ExplosionValuesStruct { get => default; }
        public override byte[] Data { get => default; }

        public struct ExplosionValues
        {
            private readonly float radius;
            private readonly float centerDamage;
            private readonly DamageFallOffType damageFallOffType;

            public float Radius { get => default; }
            public float CenterDamage { get => default; }
            public DamageFallOffType DamageFallOffType { get => default; }

            public ExplosionValues(float radius, float centerDamage, DamageFallOffType damageFallOffType) : this() { }
        }

        public ExplosionEvent(RuntimeEventType runtimeEventType, BytePacker bytePacker) { }
        public ExplosionEvent(RuntimeEventType runtimeEventType, Vector3 worldPosition, Vector3 normal) { }
        public ExplosionEvent(RuntimeEventType runtimeEventType, Vector3 worldPosition) { }
        static ExplosionEvent() { }

        public static ExplosionValues GetExplosionValuesStruct(RuntimeEventType runtimeEventType) { return default; }
        public override string ToString() { return default; }
    }
}
