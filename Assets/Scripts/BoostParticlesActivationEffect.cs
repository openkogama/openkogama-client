using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public class BoostParticlesActivationEffect : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem rayParticles;
    [SerializeField]
    private ParticleSystem bubbleParticles;
    [SerializeField]
    private List<BoosterColors> boostColors;
    [SerializeField]
    private float activationCooldown;
    private SpawnRoleModeType previousMode;
    private float activationStartTime;
    private List<BoostType> boostsToActivate;

    [Serializable]
    private struct BoosterColors
    {
        public BoostType type;
        public Color rayColor;
        public Color bubbleColor;
    }

    public BoostParticlesActivationEffect() { }

    private void Start() { }
    private void OnDestroy() { }
    private void Update() { }
    private void OnAvatarModeChange(SpawnRoleModeType newMode) { }
    private void OnAvatarSpawn() { }
    private void ActivateParticles(BoostType typeToActivate) { }
}
