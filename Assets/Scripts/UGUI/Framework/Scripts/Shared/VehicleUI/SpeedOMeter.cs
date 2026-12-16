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

        public bool IsVisible => speedGroup != null && speedGroup.alpha > 0f;

        public SpeedOMeter() { }

        private void Awake()
        {
            speedGroup.alpha = (alwaysShow ? 1f : 0f);
        }

        public override void Initialize(bool insideVehicle, MVRigidBody mvRigidBody)
        {
            rigidBody = mvRigidBody;
            updateSpeed = rigidBody != null;
            isVisible = insideVehicle || alwaysShow;
            base.RectTransform.gameObject.SetActive(isVisible);
            speedGroup.alpha = (isVisible ? 1f : 0f);
        }

        private void Fade()
        {
            if (isVisible || !(speedGroup.alpha > 0f))
            {
                return;
            }
            currFade += Time.deltaTime;
            if (currFade <= fadeTime)
            {
                speedGroup.alpha = Mathf.Lerp(1f, 0f, currFade);
            }
            if (speedGroup.alpha <= 0f)
            {
                OnShowHide?.Invoke(false, speedGroup.alpha);
                base.RectTransform.gameObject.SetActive(false);
            }
        }

        private void Show()
        {
            if (isVisible || !(speedGroup.alpha < 1f))
            {
                return;
            }
            if (currFade == 0f)
            {
                base.RectTransform.gameObject.SetActive(true);
            }
            currFade += Time.deltaTime;
            if (currFade <= fadeTime)
            {
                speedGroup.alpha = Mathf.Lerp(0f, 1f, currFade);
            }
            if (speedGroup.alpha >= 1f)
            {
                OnShowHide?.Invoke(true, speedGroup.alpha);
            }
        }

        public void UpdateSpeed()
        {
            if (updateSpeed)
            {
                float b = rigidBody.Velocity.magnitude * 3.6f;
                curSpeed = Mathf.Lerp(curSpeed, b, Time.deltaTime);
                if (curSpeed > 100f)
                {
                    fading = false;
                    if (prevFading != fading)
                    {
                        currFade = 0f;
                        prevFading = fading;
                    }
                    Show();
                }
                else
                {
                    fading = true;
                    if (prevFading != fading)
                    {
                        currFade = 0f;
                        prevFading = fading;
                    }
                    Fade();
                }
                speedText.text = ((int)curSpeed).ToString();
            }
        }
    }
}
