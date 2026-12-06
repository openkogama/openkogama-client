using System;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.UGUI.Desktop.Scripts.Shared.CubeModeling
{
    internal class CubeModelEditResetPosition : MonoBehaviour
    {
        public static UnityAction OnResetPosition;

        public CubeModelEditResetPosition() { }

        public void ClickResetPosition()
        {
            if (OnResetPosition != null)
            {
                OnResetPosition();
            }
        }
    }
}
