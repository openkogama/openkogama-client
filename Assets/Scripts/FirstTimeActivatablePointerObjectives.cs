using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class FirstTimeActivatablePointerObjectives : FirstTimeActivatableElementBase
{
    [SerializeField]
    private List<RectTransform> winningConditionTransforms;
    [SerializeField]
    private Vector2 pointerBodyDirectionOffset;
    [SerializeField]
    private List<RectTransform> bubbleContent;
    [SerializeField]
    private float bubbleLifetimeWhenVisible;
    [SerializeField]
    private float visibleDuration;
    private bool visible;
    private float currentTime;
    private const string mouseX = "Mouse X";
    private const string mouseY = "Mouse Y";
    private bool isUpdating;
    private int bubbleId;

    public override bool CanShow { get => default; }

    public FirstTimeActivatablePointerObjectives() { }

    private void Update() { }
    public override void OnShow() { }
    private IEnumerator CreateBubble() { return default; }
    private void Clear() { }
    private void OnShown() { }
    private void Destroy() { }
}
