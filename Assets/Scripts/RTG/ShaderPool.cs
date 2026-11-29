using System;
using UnityEngine;

namespace RTG
{
    public class ShaderPool : Singleton<RTG.ShaderPool>
    {
        private Shader _linearGradientCameraBk;
        private Shader _xzGrid_Plane;
        private Shader _gizmoSolidHandle;
        private Shader _tintedTexture;
        private Shader _simpleColor;
        private Shader _circleCull;
        private Shader _torusCull;
        private Shader _cylindricalTorusCull;

        public Shader LinearGradientCameraBk { get => default; }
        public Shader XZGrid_Plane { get => default; }
        public Shader GizmoSolidHandle { get => default; }
        public Shader TintedTexture { get => default; }
        public Shader SimpleColor { get => default; }
        public Shader CircleCull { get => default; }
        public Shader TorusCull { get => default; }
        public Shader CylindricalTorusCull { get => default; }

        public ShaderPool() { }
    }
}
