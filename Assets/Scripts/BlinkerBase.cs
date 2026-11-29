using System;
using System.Collections.Generic;
using UnityEngine;

public class BlinkerBase : MonoBehaviour
{
    [SerializeField]
    protected Material blinkMaterial;
    protected int layerMask;
    protected bool visible;
    protected MeshFilter[] meshFilters;
    protected Dictionary<BlinkType, Blinker> blinkers;
    protected Camera targetCamera;

    public bool Visible { get => default; set { } }
    public MeshFilter[] MeshFilters { get => default; set { } }

    public BlinkerBase() { }

    private void Awake() { }
    public void StartBlinking(BlinkType type, float duration = 1F / 0F) { }
    public void StopBlinking(BlinkType type) { }
    public virtual void LateUpdate() { }
    protected void DoBlinking() { }
    protected virtual void BeforeDraw() { }
    private void OnDestroy() { }
}
