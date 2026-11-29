using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlayerStatusPopup : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text xpProgress;
    [SerializeField]
    private ProgressBarAndroid progressBar;
    [SerializeField]
    private float duration;
    private float currentTime;

    public PlayerStatusPopup() { }

    public void Initialize() { }
    private void Update() { }
    private string FormatXP(float amount) { return default; }
}
