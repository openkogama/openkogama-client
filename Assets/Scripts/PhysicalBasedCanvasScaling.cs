using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
[RequireComponent(typeof(CanvasScaler))]
public class PhysicalBasedCanvasScaling : MonoBehaviour
{
    public static Action OnScreenDimentionsChanged;
    [Range(1f, 1000f)]
    [SerializeField]
    private float baselineDPI = 400f;
    [SerializeField]
    private Vector2 baseInchThresholds = new Vector2(5f, 3f);
    private float storedDPI;
    private Vector2 storedScreen;

    public PhysicalBasedCanvasScaling() { }

    private void Awake() { }
    private IEnumerator SetCanvasScaleCoroutine() { return default; }
    private void SetCanvasScale(float dpi, Vector2 screen) { }
    private void OnDestroy() { }
}
