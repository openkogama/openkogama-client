using System;
using UnityEngine;

[ExecuteInEditMode]
public class LineRangeIndicator : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField]
    private float lineDotDensity;
    [SerializeField]
    private float lineWidth;
    [Header("Dependencies")]
    [SerializeField]
    private MeshRenderer rangeIndicator;
    [SerializeField]
    private MeshRenderer rangeIndicator_backside;
    [SerializeField]
    private Material lineDotMaterial;
    private Material materialCopy;

    public LineRangeIndicator() { }

    protected void Awake() { }
    private void CopyMaterial() { }
    public void SetRange(float range) { }
}
