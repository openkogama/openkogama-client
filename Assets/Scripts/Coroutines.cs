using System;
using System.Collections;
using UnityEngine;

public class Coroutines : MonoBehaviour
{
    private static Coroutines instance;

    public Coroutines() { }

    private void Awake()
    {
        instance = this;
    }

    public static void Start(IEnumerator coroutine)
    {
        instance.StartCoroutine(coroutine);
    }

    public static void Stop(IEnumerator coroutine)
    {
        instance.StopCoroutine(coroutine);
    }
}
