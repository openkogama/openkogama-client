using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Orthographic3DObjectUIScaling : MonoBehaviour
{
    [SerializeField]
    private Vector2 baseInchThresholds = new Vector2(5f, 3f);
    [SerializeField]
    private bool isScalingWithX = true;
    [SerializeField]
    private bool isScalingWithY = true;
    private float storedDPI;
    private Vector3 originalScale;
    private Vector2 storedScreen;

    public Orthographic3DObjectUIScaling() { }

    private void Awake() { }
    private IEnumerator SetObjectScaleCoroutine() { return default; }
    private void SetObjectScale(float dpi, Vector2 screen) { }
    private void OnDestroy() { }
}
