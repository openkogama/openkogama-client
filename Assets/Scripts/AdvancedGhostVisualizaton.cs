using System;
using UnityEngine;

public class AdvancedGhostVisualizaton : MonoBehaviour
{
    private EffectBase currentEffect;
    private Vector3 baseScale;
    public GhostEye ghostEye;
    public GhostBody ghostBody;
    public AdvancedGhostBlinker blinker;
    public AudioSource moving;
    public AudioSource receiveDamage;
    public AudioSource weaponHitSound;

    public enum Effect
    {
        Attack = 0,
        Die = 1,
        Respawn = 2,
        None = 3
    }

    private abstract class EffectBase
    {
        protected float duration;
        protected float timeLeft;

        protected EffectBase(float duration) { }

        protected abstract void UpdateEffect(AdvancedGhostVisualizaton ghostVisualizaton);
        public abstract void Exit(AdvancedGhostVisualizaton ghost);
        public bool Update(AdvancedGhostVisualizaton ghostVisualizaton) { return default; }
    }

    private class Die : EffectBase
    {
        public Die(float duration, AdvancedGhostVisualizaton ghostVisualizaton) : base(default(float)) { }

        protected override void UpdateEffect(AdvancedGhostVisualizaton ghostVisualizaton) { }
        private Vector3 UpdateScale(AdvancedGhostVisualizaton ghostVisualizaton) { return default; }
        public override void Exit(AdvancedGhostVisualizaton ghost) { }
    }

    private class Respawn : EffectBase
    {
        public Respawn(float duration, AdvancedGhostVisualizaton ghostVisualizaton) : base(default(float)) { }

        protected override void UpdateEffect(AdvancedGhostVisualizaton ghostVisualizaton) { }
        private Vector3 UpdateScale(AdvancedGhostVisualizaton ghostVisualizaton) { return default; }
        public override void Exit(AdvancedGhostVisualizaton ghost) { }
    }

    public AdvancedGhostVisualizaton() { }

    private void Awake() { }
    private void Start() { }
    private void Update() { }
    public void SetRotationSpeed(float rotationSpeed) { }
    public void ReceivedDamage() { }
    public void ReceivedHealing() { }
    public void PlayEffect(Effect effect, float duration) { }
    private void OnEnable() { }
    private void OnDisable() { }
}
