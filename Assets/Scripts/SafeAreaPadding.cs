using System;
using UnityEngine;

[ExecuteInEditMode]
public class SafeAreaPadding : MonoBehaviour
{
    [SerializeField]
    private float cutoutAreaThreshold = 5000f;
    [SerializeField]
    private RectTransform canvasRect;

    private struct MinMaxArea
    {
        public Vector2 min;
        public Vector2 max;
        public float area;
    }

    public SafeAreaPadding() { }

    private void Start() { }
    private ValueTuple<Vector2, Vector2> CalculateMinMaxSafeAreas() { return default; }
    private MinMaxArea CalculateMinMaxWithLargestArea(Vector2 min, Vector2 max, MinMaxArea bestSetup) { return default; }
}
