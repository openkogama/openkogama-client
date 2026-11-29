using System;
using UnityEngine;

public class HackingToolDetectorSO : ScriptableObject
{
    [SerializeField]
    [Tooltip("Scans per second.")]
    private float scanFrequency;

    public float ScanFrequency { get => default; }

    public HackingToolDetectorSO() { }
}
