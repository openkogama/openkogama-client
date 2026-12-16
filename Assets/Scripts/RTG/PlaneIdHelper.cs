using System;
using System.Collections.Generic;

namespace RTG
{
    public static class PlaneIdHelper
    {
        private static List<PlaneInfo> _planeInfo = new List<PlaneInfo>();
        private static PlaneId[] _allPlaneIds = new PlaneId[] { PlaneId.XY, PlaneId.ZX, PlaneId.YZ };

        public static PlaneId[] AllPlaneIds { get => default; }

        private struct PlaneQuadrantInfo
        {
            public PlaneQuadrantId Quadrant;
            public AxisSign FirstAxisSign;
            public AxisSign SecondAxisSign;
        }

        private struct PlaneInfo
        {
            public PlaneId PlaneId;
            public List<PlaneQuadrantInfo> QuadrantInfo;
        }

        static PlaneIdHelper() { }

        public static AxisDescriptor GetFirstAxisDescriptor(PlaneId planeId, PlaneQuadrantId planeQuadrant) { return default; }
        public static AxisDescriptor GetSecondAxisDescriptor(PlaneId planeId, PlaneQuadrantId planeQuadrant) { return default; }
        public static AxisSign GetFirstAxisSign(PlaneId planeId, PlaneQuadrantId planeQuadrant) { return default; }
        public static AxisSign GetSecondAxisSign(PlaneId planeId, PlaneQuadrantId planeQuadrant) { return default; }
        public static PlaneQuadrantId GetQuadrantFromAxesSigns(PlaneId planeId, AxisSign firstAxisSign, AxisSign secondAxisSign) { return default; }
        public static int PlaneIdToFirstAxisIndex(PlaneId planeId) { return default; }
        public static int PlaneIdToSecondAxisIndex(PlaneId planeId) { return default; }
        public static PlaneId NormalAxisIndexToPlaneId(int axisIndex) { return default; }
    }
}
