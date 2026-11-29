using System;
using UnityEngine;

namespace RTG
{
    public class GizmoSolidMaterial : Singleton<RTG.GizmoSolidMaterial>
    {
        private Material _material;

        public Material Material { get => default; }
        public bool IsLit { get => default; }
        public float LightIntensity { get => default; }

        public GizmoSolidMaterial() { }

        public void ResetValuesToSensibleDefaults() { }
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
