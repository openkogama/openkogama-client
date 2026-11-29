using System;
using System.Reflection;
using System.Runtime.InteropServices;
using DG.Tweening;
using UnityEngine;

namespace DG.Tweening.Core
{
    internal class TweenLink
    {
        public readonly GameObject target;
        public readonly LinkBehaviour behaviour;
        public bool lastSeenActive;
    }
}
