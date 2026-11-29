using System;
using UnityEngine;

namespace UnityStandardAssets.CrossPlatformInput
{
    public class ButtonHandler : MonoBehaviour
    {
        public string Name;

        public ButtonHandler() { }

        private void OnEnable() { }
        private void OnDisable() { }
        public void SetDownState() { }
        public void SetUpState() { }
        public void SetAxisPositiveState() { }
        public void SetAxisNeutralState() { }
        public void SetAxisNegativeState() { }
    }
}
