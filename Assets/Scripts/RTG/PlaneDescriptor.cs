using System;

namespace RTG
{
    public struct PlaneDescriptor
    {
        private PlaneId _id;
        private PlaneQuadrantId _quadrant;
        private AxisDescriptor _firstAxisDescriptor;
        private AxisDescriptor _secondAxisDescriptor;

        public PlaneId Id { get => default; }
        public PlaneQuadrantId Quadrant { get => default; }
        public AxisSign FirstAxisSign { get => default; }
        public AxisSign SecondAxisSign { get => default; }
        public int FirstAxisIndex { get => default; }
        public int SecondAxisIndex { get => default; }
        public AxisDescriptor FirstAxisDescriptor { get => default; }
        public AxisDescriptor SecondAxisDescriptor { get => default; }

        public PlaneDescriptor(PlaneId planeId, PlaneQuadrantId planeQuadrant) : this() { }
    }
}
