using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace DG.Tweening.Plugins.Options
{
    public struct ColorOptions : IPlugOptions
    {
        public bool alphaOnly;

        public void Reset() { }
    }
}
