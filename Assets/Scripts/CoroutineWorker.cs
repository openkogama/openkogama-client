using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

internal class CoroutineWorker : MonoBehaviour
{
    public CoroutineWorker() { }

    public void RunCoroutineAndDestroy(IEnumerator coroutine) { }
    public IEnumerator Run(IEnumerator coroutine) { return default; }
}
