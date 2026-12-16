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

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Rect pixelAdjustedRect = GetPixelAdjustedRect();
        Vector4 uv = new Vector4(pixelAdjustedRect.width, pixelAdjustedRect.height, Mathf.Min(pixelAdjustedRect.width * 0.5f, pixelAdjustedRect.height * 0.5f, radius), borderThickness);
        Vector4 uv2 = new Vector4((float)fillMethod, fillAmount, fillOrigin, 0f);
        vh.AddVert(new Vector3(pixelAdjustedRect.xMin, pixelAdjustedRect.yMin, 0f), color, new Vector4(0f, 0f, 0f, 0f), uv, uv2, borderColor, new Vector3(1f, 0f, 0f), Vector4.zero);
        vh.AddVert(new Vector3(pixelAdjustedRect.xMin, pixelAdjustedRect.yMax, 0f), color, new Vector4(0f, 1f, 0f, 0f), uv, uv2, borderColor, new Vector3(0f, 1f, 0f), Vector4.zero);
        vh.AddVert(new Vector3(pixelAdjustedRect.xMax, pixelAdjustedRect.yMax, 0f), color, new Vector4(1f, 1f, 0f, 0f), uv, uv2, borderColor, new Vector3(0f, 1f, 1f), Vector4.zero);
        vh.AddVert(new Vector3(pixelAdjustedRect.xMax, pixelAdjustedRect.yMin, 0f), color, new Vector4(1f, 0f, 0f, 0f), uv, uv2, borderColor, new Vector3(0f, 0f, 1f), Vector4.zero);
        vh.AddTriangle(0, 1, 2);
        vh.AddTriangle(2, 3, 0);
    }

    protected override void OnDestroy()
    {
        StopAllCoroutines();
        base.OnDestroy();
    }
}
