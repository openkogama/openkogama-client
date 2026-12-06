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

        public static MVOrientation CurrentOrientation => MapFromScreenOrientation(Screen.orientation);

        public OrientationControl() { }

        private static void PrintLog(string s) { }

        private static MVOrientation MapFromResolution(int width, int height)
        {
            if (width < height)
            {
                return MVOrientation.Portrait;
            }
            return MVOrientation.LandscapeLeft;
        }

        private static MVOrientation MapFromDeviceOrientation(DeviceOrientation deviceOrientation) { return default; }

        private static MVOrientation MapFromScreenOrientation(ScreenOrientation screenOrientation)
        {
            switch (screenOrientation)
            {
                case ScreenOrientation.LandscapeLeft:
                    return MVOrientation.LandscapeLeft;
                case ScreenOrientation.LandscapeRight:
                    return MVOrientation.LandscapeRight;
                default:
                    return MVOrientation.Portrait;
            }
        }

        private void Start() { }
    }
}
