using System;
using System.Reflection;
using System.Runtime.InteropServices;
using DG.Tweening;

namespace DG.Tweening.Plugins.Options
{
    public struct VectorOptions : IPlugOptions
    {
        public AxisConstraint axisConstraint;
        public bool snapping;

        public void Reset() { }
    }
}
