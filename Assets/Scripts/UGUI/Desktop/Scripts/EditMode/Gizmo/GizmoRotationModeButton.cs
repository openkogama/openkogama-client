using System;
using Gamestrap;
using UnityEngine;
using UnityEngine.UI;

namespace UGUI.Desktop.Scripts.EditMode.Gizmo
{
    public class GizmoRotationModeButton : MonoBehaviour
    {
        [SerializeField]
        private UnityEngine.UI.Text text;
        private Color originalTextColor;
        private readonly Color selectedTextColor = Color.grey;
        private UnityEngine.UI.Button button;
        private GradientEffect gradient;
        private ColorBlock originalColorBlock;
        private ColorBlock selectedColorBlock;

        public GizmoRotationModeButton() { }

        private void Awake() { }
        public void ResetColors() { }
        public void Highlight() { }
    }
}
