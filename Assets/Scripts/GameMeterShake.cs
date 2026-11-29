using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class GameMeterShake : MonoBehaviour
{
    private RectTransform rectTransform;
    private Vector2 startPos;
    private IEnumerator shakeCoroutine;

    public GameMeterShake() { }

    private void Awake() { }
    public void StartShake() { }
    private IEnumerator ShakeAnimation() { return default; }
    private void OnDisable() { }
}
