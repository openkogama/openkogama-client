using System;
using System.Reflection;
using System.Runtime.InteropServices;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins.Core
{
    internal static class SpecialPluginsUtils
    {
        internal static bool SetLookAt(TweenerCore<Quaternion, Vector3, QuaternionOptions> t) { return default; }
        internal static bool SetPunch(TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> t) { return default; }
        internal static bool SetShake(TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> t) { return default; }
        internal static bool SetCameraShakePosition(TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> t) { return default; }
    }
}
