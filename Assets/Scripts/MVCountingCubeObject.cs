using System;
using UnityEngine;

public class MVCountingCubeObject : ObjectPrefab
{
    [SerializeField]
    private GameObject visualObject;
    [SerializeField]
    private AudioSource audioSource;
    [SerializeField]
    private MVCountingCubeDigits digitManager;

    public AudioSource AudioSource { get => default; }
    public MVCountingCubeDigits DigitManager { get => default; }
    public GameObject VisualObject { get => default; }

    public MVCountingCubeObject() { }

    protected override void OnValidate() { }
}
