using System;
using UnityEngine;

public class KeyFrameCallback : MonoBehaviour
{
    [SerializeField]
    private string keyFrameName;
    [SerializeField]
    private int keyFrameIndex;
    public Action callbacks;
    private bool fired;

    public string KeyFrameName { get => default; }
    public int KeyFrameIndex { get => default; }

    public KeyFrameCallback() { }

    public void Reset() { }
    public bool Evaluate(float timePassedSincePlay, AnimationCurve animationCurve) { return default; }
    public override string ToString() { return default; }
}
