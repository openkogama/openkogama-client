using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject
{
    public struct PhysicalProperties
    {
        public float friction;
        public float bouncyness;
        public float softness;
        public float staticFriction;
        public float toughness;

        public PhysicalProperties(float friction, float bouncyness, float softness, float staticFriction, float toughness)
        {
            this.friction = friction;
            this.bouncyness = bouncyness;
            this.softness = softness;
            this.staticFriction = staticFriction;
            this.toughness = toughness;
        }
    }
}
