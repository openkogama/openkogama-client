using System;
using UnityEngine;

public class OneShotPooledParticleSystem : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem particles;
    private PoolEnums type;

    public OneShotPooledParticleSystem() { }

    public static ParticleSystem Instantiate(PoolEnums type)
    {
        OneShotPooledParticleSystem oneShotPooledParticleSystem = PrefabPool.Instance.EnumPoolManager.Instantiate<OneShotPooledParticleSystem>(type);
        oneShotPooledParticleSystem.type = type;
        return oneShotPooledParticleSystem.particles;
    }

    public static ParticleSystem Instantiate(PoolEnums type, Vector3 position, Quaternion rotation, float? scale = default, Color? color = default)
    {
        OneShotPooledParticleSystem oneShotPooledParticleSystem = PrefabPool.Instance.EnumPoolManager.Instantiate<OneShotPooledParticleSystem>(type);
        oneShotPooledParticleSystem.type = type;
        oneShotPooledParticleSystem.transform.localPosition = position;
        oneShotPooledParticleSystem.transform.localRotation = rotation;
        if (scale.HasValue)
        {
            oneShotPooledParticleSystem.particles.transform.localScale = Vector3.one * scale.Value;
        }
        if (color.HasValue)
        {
            ParticleSystem.ColorOverLifetimeModule colorOverLifetime = oneShotPooledParticleSystem.particles.colorOverLifetime;
            GradientColorKey[] colorKeys = colorOverLifetime.color.gradient.colorKeys;
            for (int i = 0; i < colorKeys.Length; i++)
            {
                colorKeys[i].color = color.Value;
            }
            Gradient gradient = new Gradient();
            gradient.alphaKeys = colorOverLifetime.color.gradient.alphaKeys;
            gradient.colorKeys = colorKeys;
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);
        }
        return oneShotPooledParticleSystem.particles;
    }

    private void OnValidate()
    {
        if (particles == null)
        {
            particles = GetComponent<ParticleSystem>();
        }
    }

    private void Update()
    {
        if (particles.time >= particles.main.duration)
        {
            PrefabPool.Instance.EnumPoolManager.Return(this, type);
        }
    }
}
