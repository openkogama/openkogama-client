using System;
using UnityEngine;
using UnityEngine.UI;

namespace UGUI.Desktop.Scripts.EditMode.Gizmo
{
    [RequireComponent(typeof(UnityEngine.UI.Button))]
    public class GizmoRotationButtonNg : MonoBehaviour
    {
        [SerializeField]
        private Image memberBadge;

        public GizmoRotationButtonNg() { }

        public void Setup(bool memberRequired)
        {
            memberBadge.gameObject.SetActive(memberRequired);
        }
    }
}
