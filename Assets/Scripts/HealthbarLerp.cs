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

    private void OnEnable() { }
    public override void ExecuteEffect() { }
    private void OnDisable() { }
    private IEnumerator LerpProgress() { return default; }
}
