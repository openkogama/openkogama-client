using UnityEngine.SceneManagement;
using System;
using UnityEngine;

namespace UGUI.Shared.Scripts
{
    public class BaseDecider : MonoBehaviour
    {
        [SerializeField]
        private GameObject touchDetectionHandlerPrefab;
        [SerializeField]
        private Canvas canvas;

        public BaseDecider() { }

        private static void Log(string msg)
        {
            Debug.Log("BaseDecider - " + msg);
        }

        private void Awake()
        {
            canvas.gameObject.SetActive(value: false);
            if (MVGameControllerBase.WebPlayAsTouch)
            {
                Log("Starting directly Base");
                SceneManager.LoadScene("Base");
            }
            else
            {
                Log("Starting directly DesktopBase");
                SceneManager.LoadScene("DesktopBase");
            }
        }

        public void StartButtonPressed(bool mobile)
        {
            MVGameControllerBase.WebPlayAsTouchInitialized = true;
            MVGameControllerBase.WebPlayAsTouch = mobile;
            if (mobile)
            {
                Log("Starting by button Base");
                SceneManager.LoadScene("Base");
            }
            else
            {
                Log("Starting by button DesktopBase");
                SceneManager.LoadScene("DesktopBase");
            }
        }
    }
}
