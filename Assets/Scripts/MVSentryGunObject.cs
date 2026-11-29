using System;
using UnityEngine;

public class MVSentryGunObject : ObjectPrefab
{
    [SerializeField]
    private SentryGunScript sentryGunScript;
    [SerializeField]
    private AudioSource audioSource;

    public SentryGunScript SentryGunScript { get => default; }
    public AudioSource AudioSource { get => default; }

    public MVSentryGunObject() { }

    protected override void OnValidate() { }
}
