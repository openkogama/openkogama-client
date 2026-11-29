using System;
using UnityEngine;
using UnityEngine.UI;

public class ToolTipUI : MonoBehaviour
{
    [SerializeField]
    private RectTransform rectTransform;
    [SerializeField]
    private UnityEngine.UI.Text toolTipText;

    public ToolTipUI() { }

    public void Set(Vector2 position, string tooltip) { }
    private Vector2 GetPivot(Vector2 position) { return default; }
}
