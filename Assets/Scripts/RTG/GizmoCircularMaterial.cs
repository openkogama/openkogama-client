using System;
using UnityEngine;

namespace RTG
{
    public class GizmoCircularMaterial : Singleton<RTG.GizmoCircularMaterial>
    {
        private Type _circularType;
        private Material _circleMaterial;
        private Material _torusMaterial;
        private Material _cylindricalTorusMaterial;

        public Material CircleMaterial { get => default; }
        public Material TorusMaterial { get => default; }
        public Material CylindricalTorusMaterial { get => default; }
        public Material Material { get => default; }

        public Type CircularType
        {
            get
            {
                return _circularType;
            }
            set
            {
                _circularType = value;
            }
        }

        public bool IsLit { get => default; }
        public float LightIntensity { get => default; }

        public enum Type
        {
            Circle = 0,
            Torus = 1,
            CylindricalTorus = 2
        }

        public GizmoCircularMaterial() { }

        public void ResetValuesToSensibleDefaults() { }
        public void SetCullAlphaScale(float scale) { }
        public void SetShapeCenter(Vector3 center) { }
        public void SetTorusCoreRadius(float radius) { }
        public void SetTorusTubeRadius(float radius) { }
        public void SetCylindricalTorusRadii(float hrzRadius, float vertRadius) { }
        public void SetCamera(Camera camera) { }
        public void SetLit(bool isLit) { }
        public void SetLightDirection(Vector3 lightDir) { }
        public void SetLightIntensity(float intensity) { }
        public void SetColor(Color color) { }
        public void SetZWriteEnabled(bool isEnabled) { }
        public void SetZTestEnabled(bool isEnabled) { }
        public void SetZTestAlways() { }
        public void SetZTestLess() { }
        public void SetCullModeBack() { }
        public void SetCullModeFront() { }
        public void SetCullModeOff() { }
        public void SetPass(int passIndex) { }
    }
}
