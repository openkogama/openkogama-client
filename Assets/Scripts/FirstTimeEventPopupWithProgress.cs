using System;
using UnityEngine;
using UnityEngine.UI;

public class FirstTimeEventPopupWithProgress : FirstTimeEventPopup
{
    [SerializeField]
    private Scrollbar ProgressBar;
    [SerializeField]
    private UnityEngine.UI.Text progressText;
    private float progress;
    private float interpolationSpeed;
    private float interpolateToSize;

    private float Progress { get => default; set { } }

    public FirstTimeEventPopupWithProgress() { }

    public void SetProgress(float current, float max) { }
    private void Update() { }
}
