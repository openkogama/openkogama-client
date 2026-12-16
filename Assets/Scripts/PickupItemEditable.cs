using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PickupItemEditable : PickupItemWithDelay
{
    [SerializeField]
    protected Transform weaponParent;
    [SerializeField]
    protected Transform weaponHandle;
    [SerializeField]
    protected Transform cubeModelParent;
    [SerializeField]
    protected Animator animator;
    [SerializeField]
    protected CustomItemAudioPlayer fireAudioPlayer;
    [SerializeField]
    protected CustomItemAudioPlayer hitAudioPlayer;
    protected int hitLayerMask;
    protected GameObject cubeModelObject;
    private IEnumerator animatorRoutine;

    public int CubeModelPid { get; private set; }
    public virtual string Name { get => default; }
    protected virtual string FireSoundEffectName => "";
    protected virtual string HitSoundEffectName => "";
    protected virtual string AttackAnimationName => "";
    protected EditableItemConfiguration Configuration { get; set; }

    protected abstract class EditableItemConfiguration
    {
        public string name = "";
        public int cubeModelId = -1;
        public float maxAmmo;
        public float damage;
        public float impulseStrength;
        public float recoilStrength;
        public float fireAnimationTime;
        public float attackCooldown;
        public float range;
        public float radius;
        public int fireSoundEffect;
        public float fireSoundEffectVolume;
        public int hitSoundEffect;
        public float hitSoundEffectVolume;

        protected EditableItemConfiguration() { }
    }

    protected PickupItemEditable() { }

    public abstract bool IsSameItemData(Dictionary<object, object> itemData);
    protected abstract void SetConfiguration(Dictionary<object, object> data);
    protected abstract EditableItemConfiguration GetDefaultConfiguration();
    protected abstract void InitializeAudioPlayers();

    private void Awake()
    {
        Initialize();
    }

    protected virtual void Initialize() { }
    protected virtual void SetValuesBasedOnConfiguration() { }
    public override void OnStateChanged(Dictionary<object, object> newState) { }
    protected virtual void OnPickupNewEditableItem() { }
    protected void OnCubeModelStateChanged() { }
    protected virtual void SetAnimation() { }
    protected void PlayAnimation() { }
    protected virtual void OnHit(VoxelHit voxelHit, Ray lineOfFire) { }
    private IEnumerator DisableAnimatorCoroutine() { return default; }
    private void DisableAnimation() { }
    protected bool IsSamePickupItem(Dictionary<object, object> itemData) { return default; }
    protected virtual void InterruptFire() { }
    public override void OnUnequip() { }

    protected override void OnHolstered()
    {
        TriggerEnd();
        InterruptFire();
    }

    public override void OnEnterVehicleWithWeapon()
    {
        InterruptFire();
    }
}
