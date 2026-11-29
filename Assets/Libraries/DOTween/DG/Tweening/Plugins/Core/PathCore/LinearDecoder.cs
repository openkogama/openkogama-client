using System;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine;

namespace DG.Tweening.Plugins.Core.PathCore
{
    internal class LinearDecoder : ABSPathDecoder
    {
        internal override int minInputWaypoints { get => default; }

        public LinearDecoder() { }

        internal override void FinalizePath(Path p, Vector3[] wps, bool isClosedPath) { }
        internal override Vector3 GetPoint(float perc, Vector3[] wps, Path p, ControlPoint[] controlPoints) { return default; }
        internal void SetTimeToLengthTables(Path p, int subdivisions) { }
    }
}
