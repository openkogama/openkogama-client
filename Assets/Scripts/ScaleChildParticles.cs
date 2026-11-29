using System;
using UnityEngine;

public class ScaleChildParticles : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem Source;
    [SerializeField]
    private ParticleSystem[] ToScale;

    public ScaleChildParticles() { }

    private void Start() { }
}
