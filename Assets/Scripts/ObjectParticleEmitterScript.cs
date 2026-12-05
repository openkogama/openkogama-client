using System;
using UnityEngine;
using Object = UnityEngine.Object;

public class ObjectParticleEmitterScript : MonoBehaviour
{
    public ParticleSystem particleSystemPrefab;
    private ParticleSystem particleSystemInstance;

    public ObjectParticleEmitterScript() { }

    public void Play()
    {
        if (particleSystemPrefab != null)
        {
            particleSystemInstance = Object.Instantiate(particleSystemPrefab, transform.position, transform.rotation);
            if (particleSystemInstance != null)
            {
                particleSystemInstance.Play();
            }
            else
            {
                Debug.LogError("ParticleSystemInstance is null");
            }
        }
        else
        {
            Debug.LogError("ParticleSystemPrefab is null");
        }
    }
}
