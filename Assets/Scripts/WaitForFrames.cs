using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class WaitForFrames : CustomYieldInstruction
{
    private readonly int targetFrameCount;

    public override bool keepWaiting => targetFrameCount < Time.frameCount;

    public WaitForFrames(int frameCount)
    {
        targetFrameCount = Time.frameCount + frameCount;
    }

    public static IEnumerator WithCallback(int frameCount, UnityAction callback)
    {
        yield return new WaitForFrames(frameCount);
        callback();
    }
}
