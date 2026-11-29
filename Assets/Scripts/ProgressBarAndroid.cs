using System;
using UnityEngine;
using UnityEngine.UI;

public class ProgressBarAndroid : MonoBehaviour
{
    [SerializeField]
    private Scrollbar ProgressBar;
    private float progress;

    public float Progress { get => default; set { } }

    public ProgressBarAndroid() { }
}
