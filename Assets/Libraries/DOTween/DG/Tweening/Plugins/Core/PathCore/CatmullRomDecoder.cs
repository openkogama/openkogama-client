using System;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine;

namespace DG.Tweening.Plugins.Core.PathCore
{
    internal class CatmullRomDecoder : ABSPathDecoder
    {
        private static readonly ControlPoint[] _PartialControlPs;
        private static readonly Vector3[] _PartialWps;

        internal override int minInputWaypoints { get => default; }

        public CatmullRomDecoder() { }
        static CatmullRomDecoder() { }

        internal override void FinalizePath(Path p, Vector3[] wps, bool isClosedPath) { }
        internal override Vector3 GetPoint(float perc, Vector3[] wps, Path p, ControlPoint[] controlPoints) { return default; }
        internal void SetTimeToLengthTables(Path p, int subdivisions) { }
        internal void SetWaypointsLengths(Path p, int subdivisions) { }
    }
}
