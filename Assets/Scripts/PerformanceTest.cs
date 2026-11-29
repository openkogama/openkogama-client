using System;
using UnityEngine;

public class PerformanceTest : MonoBehaviour
{
    private int serverStartTime;
    private int debuglogInterval;
    private float clientTime;
    private static PerformanceTest _instance;

    public static PerformanceTest Instance { get => default; }

    public PerformanceTest() { }

    public void Init() { }
    private void Start() { }
    private void FixedUpdate() { }
}
