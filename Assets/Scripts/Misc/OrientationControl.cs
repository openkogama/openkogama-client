using System;
using UnityEngine;

namespace Misc
{
    public class OrientationControl : MonoBehaviour
    {
        private const bool Debugging = false;
        [SerializeField]
        private GameObject orientationWarningOverlay;
        [SerializeField]
        private RotateOrientationWarning orientationWarningScript;
        [SerializeField]
        private bool printOrientation;
        [SerializeField]
        private bool toggleShowWarning;
        private bool takeAction;
        private MVOrientation desiredOrientation;

        public static MVOrientation CurrentOrientation { get => default; }

        public OrientationControl() { }

        private static void PrintLog(string s) { }
        private static MVOrientation MapFromResolution(int width, int height) { return default; }
        private static MVOrientation MapFromDeviceOrientation(DeviceOrientation deviceOrientation) { return default; }
        private static MVOrientation MapFromScreenOrientation(ScreenOrientation screenOrientation) { return default; }
        private void Start() { }
    }
}
