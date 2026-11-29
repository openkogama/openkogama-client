using System;
using UnityEngine;

namespace RTG
{
    public class GizmoLabelMaterial : Singleton<RTG.GizmoLabelMaterial>
    {
        private Material _material;

        public Material Material { get => default; }

        public GizmoLabelMaterial() { }

        public void ResetValuesToSensibleDefaults() { }
        public void SetTexture(Texture2D texture) { }
        public void SetColor(Color color) { }
        public void SetPass(int passIndex) { }
        public void SetZWriteEnabled(bool isEnabled) { }
        public void SetZTestLessEqual() { }
        public void SetZTestAlways() { }
        public void SetZTestLess() { }
    }
}
