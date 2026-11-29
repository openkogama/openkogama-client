using System;
using System.Reflection;
using System.Runtime.InteropServices;
using DG.Tweening;

namespace DG.Tweening.Plugins.Options
{
    public struct Vector3ArrayOptions : IPlugOptions
    {
        public AxisConstraint axisConstraint;
        public bool snapping;
        internal float[] durations;

        public void Reset() { }
    }
}
