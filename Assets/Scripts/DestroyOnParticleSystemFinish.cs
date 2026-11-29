using System;
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class DestroyOnParticleSystemFinish : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem system;

    public DestroyOnParticleSystemFinish() { }

    private void Start() { }
}
