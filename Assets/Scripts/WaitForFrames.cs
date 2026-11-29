using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class WaitForFrames : CustomYieldInstruction
{
    private readonly int targetFrameCount;

    public override bool keepWaiting { get => default; }

    public WaitForFrames(int frameCount) { }

    public static IEnumerator WithCallback(int frameCount, UnityAction callback) { return default; }
}
