using System;
using UnityEngine;
using UnityEngine.UI;

namespace UGUI.Framework.Scripts.Shared.VehicleUI
{
    public class SpeedOMeter : VehicleMeterBase
    {
        public float fadeTime = 2f;
        [SerializeField]
        private CanvasGroup speedGroup;
        [SerializeField]
        private UnityEngine.UI.Text speedText;
        [SerializeField]
        private UnityEngine.UI.Text unitText;
        [SerializeField]
        private UnityEngine.UI.Text labelText;
        [SerializeField]
        private bool alwaysShow;
        public Action<bool, float> OnShowHide;
        private float curSpeed;
        private float currFade;
        private bool prevFading = true;
        private bool fading = true;
        private bool isVisible;
        private MVRigidBody rigidBody;
        private bool updateSpeed;

        public bool IsVisible { get => default; }

        public SpeedOMeter() { }

        private void Awake() { }
        public override void Initialize(bool insideVehicle, MVRigidBody mvRigidBody) { }
        private void Fade() { }
        private void Show() { }
        public void UpdateSpeed() { }
    }
}
