using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace DG.Tweening.Plugins.Options
{
    public struct RectOptions : IPlugOptions
    {
        public bool snapping;

        public void Reset() { }
    }
}
