using System;
using UnityEngine;

public class FirstTimeCubeEditFadeButtons : MonoBehaviour
{
    [SerializeField]
    private float fadeIn;
    [SerializeField]
    private CanvasGroup canvasGroup;
    private float currentTime;
    private bool doFading;

    public FirstTimeCubeEditFadeButtons() { }

    private void Awake() { }
    public void ActivateImmediate() { }
    public bool IsEnabled() { return default; }
    public void Activate() { }
    private void Update() { }
}
