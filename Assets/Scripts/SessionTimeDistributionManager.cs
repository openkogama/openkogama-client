using System;
using System.Collections.Generic;
using UnityEngine;

public class SessionTimeDistributionManager : MonoBehaviour
{
    private bool countingSessionTime;
    private float startTime;
    private Queue<int> intervals;

    public SessionTimeDistributionManager() { }

    private void Start() { }
    private void OnPlayerReady() { }
    private void Update() { }
}
