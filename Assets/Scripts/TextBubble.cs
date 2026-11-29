using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TextBubble : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField]
    private LayoutGroup bubble;
    [SerializeField]
    private RectTransform tail;
    [SerializeField]
    private CanvasGroup fadeGroup;
    [SerializeField]
    private Vector2 centerPoint;
    private List<UnityEngine.Object> content;
    private int bubbleId;
    [NonSerialized]
    public Transform transform;

    private RectTransform BubbleTransform { get => default; }
    private float HorizontalPadding { get => default; }
    private float VerticalPadding { get => default; }
    public Vector2 Position { private get => default; set { } }

    public TextBubble() { }

    private void Start() { }
    private void OnDestroy() { }
    public void Initialize(Vector2 center, int bubbleId) { }
    public void OnRemoved() { }
    public void Add(RectTransform transformContent) { }
    public void ClearContent() { }
    private void RecalcPositionWithScreenCollision() { }
    public void RecalcPositionAndSize(int inside) { }
    public void SetTransparancy(float a) { }
    protected void OnValidate() { }
    private float CalculatePivotNearEdgeOffset(float pivot) { return default; }
}
