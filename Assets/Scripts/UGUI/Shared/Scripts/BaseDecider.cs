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

        private void Awake() { }
        public void StartButtonPressed(bool mobile) { }
    }
}
