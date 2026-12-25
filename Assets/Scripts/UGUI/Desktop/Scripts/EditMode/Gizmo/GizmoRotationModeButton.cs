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

        private void Awake()
        {
            button = GetComponent<UnityEngine.UI.Button>();
            gradient = GetComponent<GradientEffect>();
            originalTextColor = text.color;
            originalColorBlock = button.colors;
            selectedColorBlock = new ColorBlock
            {
                normalColor = Color.green,
                highlightedColor = Color.green,
                pressedColor = Color.green,
                selectedColor = Color.green,
                disabledColor = originalColorBlock.disabledColor,
                colorMultiplier = originalColorBlock.colorMultiplier,
                fadeDuration = originalColorBlock.fadeDuration
            };
        }

        public void ResetColors()
        {
            gradient.enabled = true;
            text.color = originalTextColor;
            button.colors = originalColorBlock;
        }

        public void Highlight()
        {
            gradient.enabled = false;
            text.color = selectedTextColor;
            button.colors = selectedColorBlock;
        }
    }
}
