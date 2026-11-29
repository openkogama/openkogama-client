using System;
using System.Collections;
using UnityEngine;

public class Coroutines : MonoBehaviour
{
    private static Coroutines instance;

    public Coroutines() { }

    private void Awake() { }
    public static void Start(IEnumerator coroutine) { }
    public static void Stop(IEnumerator coroutine) { }
}
