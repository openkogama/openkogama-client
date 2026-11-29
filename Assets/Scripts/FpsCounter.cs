using System;
using UnityEngine;

public class FpsCounter : MonoBehaviour
{
    private static FpsCounter instance;
    private int idx;
    private float[] frameTimes;
    private FPSMetricCollector metricsCollector;
    private float fps;

    public static float Fps { get => default; }
    public static bool StartedPlaying { get; set; }

    private class FPSMetricCollector
    {
        private readonly float startTime;
        private const float timeBeforeMetricCollectionInSeconds = 30f;
        private bool metricsCollected;

        public bool IsFPSCollected { get => default; }
        public bool IsTimeForCollect { get => default; }

        public FPSMetricCollector() { }

        public void CollectFPSMetric(float averageFPS) { }
    }

    public FpsCounter() { }

    protected void Awake() { }
    protected void OnDestroy() { }
    protected void Update() { }
}
