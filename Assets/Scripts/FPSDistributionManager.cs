using System;
using System.Collections.Generic;
using UnityEngine;

public class FPSDistributionManager : MonoBehaviour
{
    private bool calculatingFPS;
    private float startTime;
    private Queue<int> intervals;

    public FPSDistributionManager() { }

    private void Start() { }
    private void OnPlayerReady() { }
    private void Update() { }
}
