using System;
using System.Collections;
using System.Collections.Generic;

public class pTween
{
    public pTween() { }

    public static IEnumerator To(float duration, float startValue, float endValue, Action<float> callback) { return default; }
    public static IEnumerator RealtimeTo(float duration, float startValue, float endValue, Action<float> callback) { return default; }
    public static IEnumerator To(float duration, Action<float> callback) { return default; }
    public static void WorkerTo(float duration, float startValue, float endValue, Action<float> callback) { }
    public static void WorkerTo(float duration, Action<float> callback) { }
}
