using System;
using UnityEngine;

namespace RTG
{
    public abstract class Shape3D
    {
        protected Shape3D() { }

        public bool Raycast(Ray ray) { return default; }
        public bool RaycastWire(Ray ray) { return default; }
        public virtual bool RaycastWire(Ray ray, out float t) { t = default; return default; }
        public abstract void RenderSolid();
        public abstract void RenderWire();
        public abstract bool Raycast(Ray ray, out float t);
        public abstract AABB GetAABB();
    }
}
