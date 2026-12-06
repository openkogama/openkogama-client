using System;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.UGUI.Desktop.Scripts.Shared.CubeModeling
{
    internal class CubeModelEditResetRotation : MonoBehaviour
    {
        public static UnityAction OnResetRotation;

        public CubeModelEditResetRotation() { }

        public void ClickResetRotation()
        {
            if (OnResetRotation != null)
            {
                OnResetRotation();
            }
        }
    }
}
