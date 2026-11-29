using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class XZGridCell
    {
        private IXZGrid _parentGrid;
        private int _xIndex;
        private int _zIndex;
        private Vector3 _min;
        private Vector3 _max;

        public IXZGrid ParentGrid { get => default; }
        public int XIndex { get => default; }
        public int ZIndex { get => default; }
        public Vector3 Min { get => default; }
        public Vector3 Max { get => default; }
        public Vector3 Center { get => default; }

        public XZGridCell(int xIndex, int zIndex, Vector3 min, Vector3 max, IXZGrid parentGrid) { }

        public static XZGridCell FromPoint(Vector3 point, float cellSizeX, float cellSizeZ, IXZGrid parentGrid) { return default; }
        public List<Vector3> GetCenterAndCorners() { return default; }
    }
}
