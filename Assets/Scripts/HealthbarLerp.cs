using System;
using System.Collections;
using System.Collections.Generic;
using GameMeterVisuals;
using UnityEngine;

public class HealthbarLerp : GameMeterVisualEffect
{
    [SerializeField]
    private ProgressBar progressBar;
    [SerializeField]
    private ProgressBar targetProgressBar;
    private float lerpStart;
    private float startProgress;
    private bool isInitialized;

    public HealthbarLerp() { }

    private void OnEnable()
    {
        progressBar.Progress = targetProgressBar.Progress;
        isInitialized = true;
    }

    public override void ExecuteEffect()
    {
        if (gameObject.activeInHierarchy && isInitialized)
        {
            if (progressBar.Progress < targetProgressBar.Progress)
            {
                progressBar.Progress = targetProgressBar.Progress;
            }
            lerpStart = Time.realtimeSinceStartup;
            startProgress = progressBar.Progress;
            StopAllCoroutines();
            StartCoroutine(LerpProgress());
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        progressBar.Progress = targetProgressBar.Progress;
    }

    private IEnumerator LerpProgress() { return default; }
}
