using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.WorldObjectTypes.MeleeWeapon;
using MV.Common;
using MV.WorldObject;
using MV.WorldObject.RuntimeEvents;
using UnityEngine;

public class PickupItemMeleeWeapon : PickupItemEditable
{
    [SerializeField]
    private MeleeWeaponAnimationEventHandler animationEventHandler;
    private IEnumerator checkHitCoroutine;
    private bool isUnequipped;

    public override AvatarItemType Type => AvatarItemType.MeleeWeapon;
    public override bool FirstPerson => false;
    public override bool GunMode => false;
    public override int MaxAmmo => 0;
    public Color TrailColor => Configuration.trailColor;
    public Color HitEffectColor => Configuration.hitEffectColor;

    protected new MeleeWeaponConfiguration Configuration
    {
        get
        {
            return (MeleeWeaponConfiguration)base.Configuration;
        }
        set
        {
            base.Configuration = value;
        }
    }

    protected override string FireSoundEffectName => MeleeWeaponData.fireSoundEffects[Configuration.fireSoundEffect];
    protected override string HitSoundEffectName => MeleeWeaponData.hitSoundEffects[Configuration.hitSoundEffect];
    protected override string AttackAnimationName => "MeleeWeaponSwing";

    protected class MeleeWeaponConfiguration : PickupItemEditable.EditableItemConfiguration
    {
        public Color trailColor;
        public Color hitEffectColor;

        public MeleeWeaponConfiguration() { }
    }

    public PickupItemMeleeWeapon() { }

    protected override void InitializeAudioPlayers()
    {
        fireAudioPlayer = Instantiate(fireAudioPlayer, transform);
        hitAudioPlayer = Instantiate(hitAudioPlayer, transform);
        fireAudioPlayer.Initialize(MeleeWeaponData.fireSoundEffects);
        hitAudioPlayer.Initialize(MeleeWeaponData.hitSoundEffects);
    }

    protected override EditableItemConfiguration GetDefaultConfiguration()
    {
        return new MeleeWeaponConfiguration
        {
            name = (string)MeleeWeaponData.DefaultValue(MeleeWeaponData.Keys.Name),
            damage = (float)MeleeWeaponData.DefaultValue(MeleeWeaponData.Keys.Damage),
            impulseStrength = (float)MeleeWeaponData.DefaultValue(MeleeWeaponData.Keys.ImpulseStrength),
            recoilStrength = (float)MeleeWeaponData.DefaultValue(MeleeWeaponData.Keys.RecoilStrength),
            fireAnimationTime = (float)MeleeWeaponData.DefaultValue(MeleeWeaponData.Keys.AttackAnimationTime),
            attackCooldown = (float)MeleeWeaponData.DefaultValue(MeleeWeaponData.Keys.AttackCooldown),
            range = (float)MeleeWeaponData.DefaultValue(MeleeWeaponData.Keys.Range),
            radius = (float)MeleeWeaponData.DefaultValue(MeleeWeaponData.Keys.Radius),
            fireSoundEffect = (int)MeleeWeaponData.DefaultValue(MeleeWeaponData.Keys.FireSoundEffect),
            hitSoundEffect = (int)MeleeWeaponData.DefaultValue(MeleeWeaponData.Keys.HitSoundEffect),
            trailColor = MeleeWeaponData.DefaultColor(MeleeWeaponData.Keys.TrailColor),
            hitEffectColor = MeleeWeaponData.DefaultColor(MeleeWeaponData.Keys.HitEffectColor)
        };
    }

    protected override void SetConfiguration(Dictionary<object, object> itemData)
    {
        Configuration.cubeModelId = itemData.GetValueOrDefault(MeleeWeaponData.Keys.CubeModelId, Configuration.cubeModelId);
        Configuration.name = itemData.GetValueOrDefault(MeleeWeaponData.Keys.Name, Configuration.name);
        Configuration.damage = itemData.GetValueOrDefault(MeleeWeaponData.Keys.Damage, Configuration.damage);
        Configuration.impulseStrength = itemData.GetValueOrDefault(MeleeWeaponData.Keys.ImpulseStrength, Configuration.impulseStrength);
        Configuration.recoilStrength = itemData.GetValueOrDefault(MeleeWeaponData.Keys.RecoilStrength, Configuration.recoilStrength);
        Configuration.fireAnimationTime = itemData.GetValueOrDefault(MeleeWeaponData.Keys.AttackAnimationTime, Configuration.fireAnimationTime);
        Configuration.attackCooldown = itemData.GetValueOrDefault(MeleeWeaponData.Keys.AttackCooldown, Configuration.attackCooldown);
        Configuration.range = itemData.GetValueOrDefault(MeleeWeaponData.Keys.Range, Configuration.range);
        Configuration.radius = itemData.GetValueOrDefault(MeleeWeaponData.Keys.Radius, Configuration.radius);
        Configuration.fireSoundEffect = itemData.GetValueOrDefault(MeleeWeaponData.Keys.FireSoundEffect, Configuration.fireSoundEffect);
        Configuration.hitSoundEffect = itemData.GetValueOrDefault(MeleeWeaponData.Keys.HitSoundEffect, Configuration.hitSoundEffect);
        Configuration.trailColor = itemData.GetColorOrDefault(MeleeWeaponData.Keys.TrailColor, Configuration.trailColor);
        Configuration.hitEffectColor = itemData.GetColorOrDefault(MeleeWeaponData.Keys.HitEffectColor, Configuration.hitEffectColor);
    }

    protected override void OnPickupNewEditableItem()
    {
        Vector3 localPosition = muzzlePoint.localPosition;
        localPosition.y = (Configuration.range + Configuration.radius) * (1f / muzzlePoint.lossyScale.x) * 0.5f;
        muzzlePoint.localPosition = localPosition;
    }

    protected override void OnFire(bool isLocal)
    {
        fireAudioPlayer.SetPitch(Mathf.Clamp(fireAudioPlayer.ClipLength / Configuration.fireAnimationTime, 0f, 1.5f));
        fireAudioPlayer.PlayClip(Configuration.fireSoundEffect, useAudioManager: false);
        PlayAnimation();
        if (checkHitCoroutine != null)
        {
            Coroutines.Stop(checkHitCoroutine);
        }
        checkHitCoroutine = CheckHitCoroutine(isLocal);
        Coroutines.Start(checkHitCoroutine);
        isFiring = false;
    }

    private IEnumerator CheckHitCoroutine(bool isLocal)
    {
        yield return new WaitForSeconds(Configuration.fireAnimationTime * 0.5f);
        if (!isUnequipped)
        {
            CheckHit(isLocal);
        }
        checkHitCoroutine = null;
    }

    private void CheckHit(bool isLocal)
    {
        float radius = Configuration.radius;
        Ray ray = new Ray(weaponHandle.position - owner.LookDirection * radius, owner.LookDirection);
        List<VoxelHit> list = CollisionDetection.MVSphereCastAll(ray, radius, Configuration.range + radius, owner.IgnoreWOIDs, hitLayerMask);
        if (list.Count > 0)
        {
            OnHit(list, ray);
            if (isLocal)
            {
                OnLocalHit(list);
            }
        }
    }

    private void OnHit(List<VoxelHit> voxelHits, Ray lineOfFire)
    {
        if (voxelHits.Count == 0)
        {
            return;
        }
        ParticleSystem particleSystem = OneShotPooledParticleSystem.Instantiate(PoolEnums.WhiteSparks, voxelHits[0].point, Quaternion.FromToRotation(Vector3.up, voxelHits[0].normal), null, Configuration.hitEffectColor);
        ParticleSystem.EmissionModule emission = particleSystem.emission;
        emission.SetBursts(new ParticleSystem.Burst[]
        {
            new ParticleSystem.Burst(0f, 30)
        });
        hitAudioPlayer.PlayClip(Configuration.hitSoundEffect, useAudioManager: true, voxelHits[0].point);
        foreach (VoxelHit voxelHit in voxelHits)
        {
            OnHit(voxelHit, lineOfFire);
        }
    }

    private void OnLocalHit(List<VoxelHit> voxelHits)
    {
        if (voxelHits.Count == 0)
        {
            return;
        }
        MVGameControllerBase.Game.World.RuntimeEventManager.SendRuntimeEvent(new ExplosionEvent(RuntimeEventType.MeleeWeaponTerrainDestroy, voxelHits[0].point, voxelHits[0].normal));
        foreach (VoxelHit voxelHit in voxelHits)
        {
            OnLocalHit(voxelHit);
        }
    }

    private void OnLocalHit(VoxelHit voxelHit)
    {
        int woIDHighestInHierarchyWithComponent = MVGameControllerBase.WOCM.GetWoIDHighestInHierarchyWithComponent<InteractionDataHandlerBase>(voxelHit.woId);
        MVWorldObjectClient worldObjectClient = MVGameControllerBase.WOCM.GetWorldObjectClient(woIDHighestInHierarchyWithComponent);
        if (worldObjectClient == null || worldObjectClient.InteractionDataHandlerBase == null || MVGameControllerBase.Game.LocalPlayer.IsOnSameTeam(worldObjectClient))
        {
            return;
        }
        Vector3 lookDirection = owner.LookDirection;
        if (lookDirection.y > 0.02f && lookDirection.y < 0.9f)
        {
            lookDirection.y = 0.9f;
            lookDirection.Normalize();
        }
        InteractionData interaction = new InteractionData(InteractionPackageType.MeleeWeaponHit, Configuration.damage, lookDirection * Configuration.impulseStrength, PlayerKilledByType.MeleeWeapon);
        worldObjectClient.InteractionDataHandlerBase.HandleInteraction(owner, interaction, interactionIsLocal: false);
        MVRigidBody component = owner.GetComponent<MVRigidBody>();
        if (component != null && Configuration.recoilStrength > 0f)
        {
            component.AddImpulse(-owner.LookDirection * Configuration.recoilStrength);
        }
    }

    public override void UpdateWithDirection(Vector3 dir) { }

    public override bool IsSameItemData(Dictionary<object, object> itemData)
    {
        return Configuration.name == itemData.GetValueOrDefault(MeleeWeaponData.Keys.Name, "error")
            && Configuration.damage == itemData.GetValueOrDefault(MeleeWeaponData.Keys.Damage, -1f)
            && Configuration.impulseStrength == itemData.GetValueOrDefault(MeleeWeaponData.Keys.ImpulseStrength, -1f)
            && Configuration.recoilStrength == itemData.GetValueOrDefault(MeleeWeaponData.Keys.RecoilStrength, -1f)
            && Configuration.fireAnimationTime == itemData.GetValueOrDefault(MeleeWeaponData.Keys.AttackAnimationTime, -1f)
            && Configuration.attackCooldown == itemData.GetValueOrDefault(MeleeWeaponData.Keys.AttackCooldown, -1f)
            && Configuration.range == itemData.GetValueOrDefault(MeleeWeaponData.Keys.Range, -1f)
            && Configuration.radius == itemData.GetValueOrDefault(MeleeWeaponData.Keys.Radius, -1f)
            && Configuration.fireSoundEffect == itemData.GetValueOrDefault(MeleeWeaponData.Keys.FireSoundEffect, -1)
            && Configuration.hitSoundEffect == itemData.GetValueOrDefault(MeleeWeaponData.Keys.HitSoundEffect, -1)
            && Configuration.trailColor == itemData.GetColorOrDefault(MeleeWeaponData.Keys.TrailColor, new Color(-1f, -1f, -1f))
            && Configuration.hitEffectColor == itemData.GetColorOrDefault(MeleeWeaponData.Keys.HitEffectColor, new Color(-1f, -1f, -1f));
    }

    public override void OnUnequip()
    {
        isUnequipped = true;
        InterruptFire();
    }

    protected override void InterruptFire()
    {
        base.InterruptFire();
        animationEventHandler.MeleeWeaponArcEnd();
        fireAudioPlayer.Stop();
        if (checkHitCoroutine != null)
        {
            Coroutines.Stop(checkHitCoroutine);
            checkHitCoroutine = null;
        }
    }
}
