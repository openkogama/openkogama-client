using System;
using UnityEngine;

namespace RTG
{
    public class GizmoLineMaterial : Singleton<RTG.GizmoLineMaterial>
    {
        private Material _material;

        public Material Material { get => default; }

        public GizmoLineMaterial() { }

        public void ResetValuesToSensibleDefaults() { }
        public void SetColor(Color color) { }
        public void SetPass(int passIndex) { }
        public void SetZWriteEnabled(bool isEnabled) { }
        public void SetZTestLessEqual() { }
        public void SetZTestAlways() { }
        public void SetZTestLess() { }
    }
}
