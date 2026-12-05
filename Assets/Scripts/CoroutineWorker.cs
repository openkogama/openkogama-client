using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

internal class CoroutineWorker : MonoBehaviour
{
    public CoroutineWorker() { }

    public void RunCoroutineAndDestroy(IEnumerator coroutine)
    {
        StartCoroutine(coroutine);
        Debug.Log("RunCoroutineAndDestroy");
    }

    public IEnumerator Run(IEnumerator coroutine)
    {
        yield return StartCoroutine(coroutine);
        Object.Destroy(gameObject);
        Debug.Log("Destroyed coroutine worker.");
    }
}
