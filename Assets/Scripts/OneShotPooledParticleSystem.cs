using System;
using UnityEngine;

public class OneShotPooledParticleSystem : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem particles;
    private PoolEnums type;

    public OneShotPooledParticleSystem() { }

    public static ParticleSystem Instantiate(PoolEnums type) { return default; }
    public static ParticleSystem Instantiate(PoolEnums type, Vector3 position, Quaternion rotation, float? scale = default, Color? color = default) { return default; }
    private void OnValidate() { }
    private void Update() { }
}
