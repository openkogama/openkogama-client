using System;
using System.Reflection;
using System.Runtime.InteropServices;
using DG.Tweening;

namespace DG.Tweening.Core
{
    public abstract class ABSSequentiable
    {
        internal TweenType tweenType;
        internal float sequencedPosition;
        internal float sequencedEndPosition;
        internal TweenCallback onStart;

        protected ABSSequentiable() { }
    }
}
