using System;
using UnityEngine;
using Object = UnityEngine.Object;

[RequireComponent(typeof(ParticleSystem))]
public class DestroyOnParticleSystemFinish : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem system;

    public DestroyOnParticleSystemFinish() { }

    private void Start()
    {
        Object.Destroy(gameObject, system.main.duration + system.main.startLifetime.constant);
    }
}
