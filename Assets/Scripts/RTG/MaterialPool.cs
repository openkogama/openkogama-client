using System;
using UnityEngine;

namespace RTG
{
    public class MaterialPool : Singleton<RTG.MaterialPool>
    {
        private Material _linearGradientCameraBk;
        private Material _xzGrid_Plane;
        private Material _gizmoSolidHandle;
        private Material _tintedTexture;
        private Material _simpleColor;
        private Material _circleCull;
        private Material _torusCull;
        private Material _cylindricalTorusCull;

        public Material LinearGradientCameraBk { get => default; }
        public Material XZGrid_Plane { get => default; }
        public Material GizmoSolidHandle { get => default; }
        public Material TintedTexture { get => default; }
        public Material SimpleColor { get => default; }
        public Material CircleCull { get => default; }
        public Material TorusCull { get => default; }
        public Material CylindricalTorusCull { get => default; }

        public MaterialPool() { }
    }
}
