using System;
using UnityEngine;

namespace UGUI.Desktop.Scripts.EditMode.Gizmo
{
    public class GizmoRotationButtonHolderNg : MonoBehaviour
    {
        [SerializeField]
        private GizmoRotationButtonNg leftButton;
        [SerializeField]
        private GizmoRotationButtonNg rightButton;
        [SerializeField]
        private GizmoRotationButtonNg flipButton;

        public GizmoRotationButtonHolderNg() { }

        public void Setup(bool canRotate, bool memberRequired)
        {
            gameObject.SetActive(canRotate);
            leftButton.Setup(memberRequired);
            rightButton.Setup(memberRequired);
            flipButton.gameObject.SetActive(canRotate);
            flipButton.Setup(memberRequired);
        }
    }
}
