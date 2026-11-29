using System;
using UnityEngine;

namespace RTG
{
    public class MeshPool : Singleton<RTG.MeshPool>
    {
        private Mesh _unitTorus;
        private Mesh _unitCylindricalTorus;
        private Mesh _unitBox;
        private Mesh _unitWireBox;
        private Mesh _unitPyramid;
        private Mesh _unitWirePyramid;
        private Mesh _unitTriangularPrism;
        private Mesh _unitWireTriangularPrism;
        private Mesh _unitCone;
        private Mesh _unitCylinder;
        private Mesh _unitSphere;
        private Mesh _unitCoordSystem;
        private Mesh _unitSegmentX;
        private Mesh _unitQuadXY;
        private Mesh _unitQuadXZ;
        private Mesh _unitWireQuadXY;
        private Mesh _unitCircleXY;
        private Mesh _unitWireCircleXY;
        private Mesh _unitRightAngledTriangleXY;
        private Mesh _unitWireRightAngledTriangleXY;
        private Mesh _unitEqTriangleXY;
        private Mesh _unitWireEqTriangleXY;

        public Mesh UnitTorus { get => default; }
        public Mesh UnitCylindricalTorus { get => default; }
        public Mesh UnitQuadXY { get => default; }
        public Mesh UnitQuadXZ { get => default; }
        public Mesh UnitBox { get => default; }
        public Mesh UnitWireBox { get => default; }
        public Mesh UnitPyramid { get => default; }
        public Mesh UnitWirePyramid { get => default; }
        public Mesh UnitTriangularPrism { get => default; }
        public Mesh UnitWireTriangularPrism { get => default; }
        public Mesh UnitCone { get => default; }
        public Mesh UnitCylinder { get => default; }
        public Mesh UnitSphere { get => default; }
        public Mesh UnitCoordSystem { get => default; }
        public Mesh UnitSegmentX { get => default; }
        public Mesh UnitWireQuadXY { get => default; }
        public Mesh UnitCircleXY { get => default; }
        public Mesh UnitWireCircleXY { get => default; }
        public Mesh UnitRightAngledTriangleXY { get => default; }
        public Mesh UnitWireRightAngledTriangleXY { get => default; }
        public Mesh UnitEqTriangleXY { get => default; }
        public Mesh UnitWireEqTriangleXY { get => default; }

        public MeshPool() { }
    }
}
