using System;
using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
[RequireComponent(typeof(CanvasRenderer))]
public class RoundedRectangle : Image
{
    public float radius = 50f;
    public float borderThickness;
    public Color borderColor = Color.black;

    public Rect Rectangle => GetPixelAdjustedRect();

    public RoundedRectangle() { }

    protected override void OnPopulateMesh(VertexHelper vh) { }
    protected override void OnDestroy() { }
}
