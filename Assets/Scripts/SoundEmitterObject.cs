using System;
using UnityEngine;

public class SoundEmitterObject : ObjectPrefab
{
    [SerializeField]
    private GameObject visualObject;
    [SerializeField]
    private SoundEmitterActiveCheck soundCheck;
    [SerializeField]
    private AudioSource audioSource;

    public GameObject VisualObject { get => default; }
    public SoundEmitterActiveCheck SoundCheck { get => default; }
    public AudioSource AudioSource { get => default; }

    public SoundEmitterObject() { }
}
