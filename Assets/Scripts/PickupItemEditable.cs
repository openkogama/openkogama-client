using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
    public virtual string Name => Configuration.name;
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

    protected virtual void Initialize()
    {
        hitLayerMask = LayerMask.GetMask("Default", "Player");
        if (MainCameraManager.IsCameraForcedFirstPerson && firstPersonTransform == null)
        {
            GameObject gameObject = new GameObject("FirstPersonTransform");
            gameObject.transform.SetParent(transform);
            gameObject.transform.localPosition = Vector3.zero;
            firstPersonTransform = gameObject.transform;
        }
        InitializeAudioPlayers();
        Configuration = GetDefaultConfiguration();
        SetValuesBasedOnConfiguration();
    }

    protected virtual void SetValuesBasedOnConfiguration()
    {
        OnCubeModelStateChanged();
        SetAnimation();
        fireInterval = Mathf.Max(Configuration.attackCooldown, Configuration.fireAnimationTime);
    }

    public override void OnStateChanged(Dictionary<object, object> newState)
    {
        Dictionary<object, object> valueOrDefault = newState.GetValueOrDefault<Dictionary<object, object>>("itemData");
        if (valueOrDefault != null && !IsSamePickupItem(valueOrDefault))
        {
            InterruptFire();
            SetConfiguration(valueOrDefault);
            SetValuesBasedOnConfiguration();
            OnPickupNewEditableItem();
        }
    }

    protected virtual void OnPickupNewEditableItem()
    {
    }

    protected void OnCubeModelStateChanged()
    {
        MVWorldObjectClient worldObjectClient = MVGameControllerBase.WOCM.GetWorldObjectClient(Configuration.cubeModelId);
        if (worldObjectClient != null)
        {
            if (cubeModelObject != null)
            {
                Destroy(cubeModelObject);
                cubeModelObject = null;
            }
            MVCubeModelInstance mVCubeModelInstance = (MVCubeModelInstance)worldObjectClient;
            CubeModelPid = mVCubeModelInstance.PrototypeCubeModel.PrototypeID;
            cubeModelObject = CloneCubeModelInstance(mVCubeModelInstance, forceVisible: true);
            Transform transform = cubeModelObject.transform;
            transform.SetParent(cubeModelParent);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;
        }
    }

    protected virtual void SetAnimation()
    {
        if (animator != null && animator.runtimeAnimatorController != null && animator.runtimeAnimatorController.animationClips != null && animator.runtimeAnimatorController.animationClips.Length > 0)
        {
            animator.speed = animator.runtimeAnimatorController.animationClips[0].length / Configuration.fireAnimationTime;
        }
    }

    protected void PlayAnimation()
    {
        if (animator != null)
        {
            animator.enabled = true;
            animator.Play(AttackAnimationName, 0, 0f);
            if (animatorRoutine != null)
            {
                Coroutines.Stop(animatorRoutine);
            }
            animatorRoutine = DisableAnimatorCoroutine();
            Coroutines.Start(animatorRoutine);
        }
    }

    protected virtual void OnHit(VoxelHit voxelHit, Ray lineOfFire)
    {
        int woIDHighestInHierarchyWithComponent = MVGameControllerBase.WOCM.GetWoIDHighestInHierarchyWithComponent<InteractionDataHandlerBase>(voxelHit.woId);
        IBulletImpactVisualizer bulletImpactVisualizer = MVGameControllerBase.WOCM.GetWorldObjectClient(woIDHighestInHierarchyWithComponent) as IBulletImpactVisualizer;
        if (bulletImpactVisualizer != null)
        {
            bulletImpactVisualizer.VisualizeBulletImpact(voxelHit, lineOfFire, owner.WorldObjectOwner.OwnerActorNr, Configuration.damage);
        }
    }

    private IEnumerator DisableAnimatorCoroutine()
    {
        yield return new WaitForSeconds(Configuration.fireAnimationTime + 0.5f);
        animatorRoutine = null;
        DisableAnimation();
    }

    private void DisableAnimation()
    {
        if (animator != null)
        {
            animator.enabled = false;
            weaponParent.localRotation = Quaternion.identity;
        }
    }

    protected bool IsSamePickupItem(Dictionary<object, object> itemData)
    {
        return Configuration.cubeModelId == itemData.GetValueOrDefault("CubeModelId", -1) && IsSameItemData(itemData);
    }

    protected virtual void InterruptFire()
    {
        isFiring = false;
        if (fireAudioPlayer != null)
        {
            fireAudioPlayer.Stop();
        }
        if (animatorRoutine != null)
        {
            Coroutines.Stop(animatorRoutine);
            animatorRoutine = null;
            DisableAnimation();
        }
    }

    public override void OnUnequip()
    {
        InterruptFire();
    }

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
