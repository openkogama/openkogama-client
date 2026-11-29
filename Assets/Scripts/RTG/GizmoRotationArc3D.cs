using System;
using UnityEngine;

namespace RTG
{
    public class GizmoRotationArc3D
    {
        private ArcShape3D _arc;

        public float RotationAngle { get => default; set { } }
        public float Radius { get => default; set { } }

        public GizmoRotationArc3D() { }

        public void SetArcData(Vector3 rotationAxis, Vector3 arcOrigin, Vector3 arcStart, float radius) { }
        public void Render(GizmoRotationArc3DLookAndFeel lookAndFeel) { }
    }
}
