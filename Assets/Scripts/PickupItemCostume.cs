using System;
using System.Collections.Generic;
using Assets.Scripts.WorldObjectTypes.Costume;
using MV.Common;
using UnityEngine;

public class PickupItemCostume : PickupItemEditable
{
    [SerializeField]
    private TrailRenderer trailRenderer;
    private BoxCollider costumeTriggerCollider;

    public override AvatarItemType Type => AvatarItemType.Costume;
    public override bool FirstPerson => false;
    public override bool GunMode => false;
    public override bool CanHolster => false;
    public override int MaxAmmo => 0;
    public Color TrailColor => Configuration.trailColor;

    protected new CostumeConfiguration Configuration
    {
        get
        {
            return (CostumeConfiguration)base.Configuration;
        }
        set
        {
            base.Configuration = value;
        }
    }

    protected class CostumeConfiguration : PickupItemEditable.EditableItemConfiguration
    {
        public float health;
        public float movementSpeed;
        public float trailLength;
        public bool isPlayerInvisible;
        public bool playersCanCollide;
        public bool isTrailEnabled;
        public Color trailColor;

        public CostumeConfiguration() { }
    }

    public PickupItemCostume() { }

    protected override void Initialize()
    {
        MVGameControllerBase.Game.MVPlayerContainer.OnLocalPlayerTeamChanged = (Action)Delegate.Combine(MVGameControllerBase.Game.MVPlayerContainer.OnLocalPlayerTeamChanged, new Action(OnLocalPlayerTeamChanged));
        base.Initialize();
    }

    protected override EditableItemConfiguration GetDefaultConfiguration()
    {
        return new CostumeConfiguration
        {
            name = (string)CostumeData.DefaultValue(CostumeData.Keys.Name),
            health = (float)CostumeData.DefaultValue(CostumeData.Keys.Health),
            movementSpeed = (float)CostumeData.DefaultValue(CostumeData.Keys.MovementSpeed),
            trailLength = (float)CostumeData.DefaultValue(CostumeData.Keys.TrailLength),
            isPlayerInvisible = (bool)CostumeData.DefaultValue(CostumeData.Keys.PlayerInvisible),
            isTrailEnabled = (bool)CostumeData.DefaultValue(CostumeData.Keys.TrailEnabled),
            trailColor = CostumeData.DefaultColor(CostumeData.Keys.TrailColor)
        };
    }

    protected override void SetConfiguration(Dictionary<object, object> itemData)
    {
        Configuration.cubeModelId = itemData.GetValueOrDefault(CostumeData.Keys.CubeModelId, Configuration.cubeModelId);
        Configuration.name = itemData.GetValueOrDefault(CostumeData.Keys.Name, Configuration.name);
        Configuration.health = itemData.GetValueOrDefault(CostumeData.Keys.Health, Configuration.health);
        Configuration.movementSpeed = itemData.GetValueOrDefault(CostumeData.Keys.MovementSpeed, Configuration.movementSpeed);
        Configuration.trailLength = itemData.GetValueOrDefault(CostumeData.Keys.TrailLength, Configuration.trailLength);
        Configuration.isPlayerInvisible = itemData.GetValueOrDefault(CostumeData.Keys.PlayerInvisible, Configuration.isPlayerInvisible);
        Configuration.playersCanCollide = itemData.GetValueOrDefault(CostumeData.Keys.PlayersCanCollide, Configuration.playersCanCollide);
        Configuration.isTrailEnabled = itemData.GetValueOrDefault(CostumeData.Keys.TrailEnabled, Configuration.isTrailEnabled);
        Configuration.trailColor = itemData.GetColorOrDefault(CostumeData.Keys.TrailColor, Configuration.trailColor);
    }

    protected override void OnPickupNewEditableItem()
    {
        OnCubeModelStateChanged();
        OnArcTrailStateChanged();
        OnCollisionStateChanged();
        OnAvatarInvisibleStateChanged();
    }

    public override void OnStateChanged(Dictionary<object, object> newState)
    {
        base.OnStateChanged(newState);
        OnHealthStateChanged();
        OnSpeedStateChanged();
    }

    private void OnHealthStateChanged()
    {
        MVAvatarLocal mVAvatarLocal = owner.WorldObjectOwner as MVAvatarLocal;
        if (mVAvatarLocal != null && (float)mVAvatarLocal.BaseMaxHealth != Configuration.health)
        {
            mVAvatarLocal.BaseMaxHealth = (int)Configuration.health;
        }
    }

    private void OnSpeedStateChanged()
    {
        MVAvatarLocal mVAvatarLocal = owner.WorldObjectOwner as MVAvatarLocal;
        if (mVAvatarLocal != null && mVAvatarLocal.AvatarMotor.WalkSpeedBase != Configuration.movementSpeed)
        {
            mVAvatarLocal.AvatarMotor.WalkSpeedBase = Configuration.movementSpeed;
        }
    }

    private void OnArcTrailStateChanged()
    {
        trailRenderer.enabled = Configuration.isTrailEnabled;
        if (Configuration.isTrailEnabled)
        {
            float num = ((Configuration.trailLength <= 0.5f) ? 1f : (1f / (Configuration.trailLength / 0.5f)));
            Gradient gradient = new Gradient();
            gradient.alphaKeys = new GradientAlphaKey[]
            {
                new GradientAlphaKey(0f, num * 0.2f),
                new GradientAlphaKey(Configuration.trailColor.a, num * 0.25f),
                new GradientAlphaKey(0f, 1f)
            };
            gradient.colorKeys = new GradientColorKey[]
            {
                new GradientColorKey(Configuration.trailColor, 0f),
                new GradientColorKey(Configuration.trailColor, 1f)
            };
            trailRenderer.colorGradient = gradient;
            trailRenderer.time = Configuration.trailLength;
        }
    }

    private void OnCollisionStateChanged()
    {
        MVAvatarLocal mVAvatarLocal = owner.WorldObjectOwner as MVAvatarLocal;
        if (!Configuration.playersCanCollide)
        {
            Collider[] componentsInChildren = cubeModelParent.GetComponentsInChildren<Collider>();
            foreach (Collider collider in componentsInChildren)
            {
                collider.enabled = false;
            }
            if (costumeTriggerCollider != null)
            {
                if (mVAvatarLocal != null)
                {
                    mVAvatarLocal.TriggingColliders.RemoveCollider(costumeTriggerCollider);
                }
                costumeTriggerCollider.enabled = false;
            }
            return;
        }
        if (cubeModelObject == null)
        {
            return;
        }
        Vector3 vector = Vector3.one * float.MaxValue;
        Vector3 vector2 = Vector3.one * float.MinValue;
        MeshRenderer[] componentsInChildren2 = cubeModelObject.GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer meshRenderer in componentsInChildren2)
        {
            MeshCollider component;
            if (meshRenderer.TryGetComponent<MeshCollider>(out component))
            {
                component.convex = false;
                component.enabled = true;
            }
            BoxCollider component2 = meshRenderer.GetComponent<BoxCollider>();
            if (component2 != null)
            {
                Vector3 vector3 = component2.size * 0.5f;
                vector = Vector3.Min(vector, component2.center - vector3);
                vector2 = Vector3.Max(vector2, component2.center + vector3);
            }
        }
        if (costumeTriggerCollider != null)
        {
            if (mVAvatarLocal != null)
            {
                mVAvatarLocal.TriggingColliders.RemoveCollider(costumeTriggerCollider);
            }
            Destroy(costumeTriggerCollider);
        }
        costumeTriggerCollider = gameObject.AddComponent<BoxCollider>();
        costumeTriggerCollider.size = (vector2 - vector) * (cubeModelObject.transform.lossyScale.x / transform.lossyScale.x);
        costumeTriggerCollider.center = Vector3.zero;
        costumeTriggerCollider.isTrigger = true;
        costumeTriggerCollider.enabled = true;
        if (mVAvatarLocal != null)
        {
            mVAvatarLocal.TriggingColliders.SetActiveCollider(costumeTriggerCollider);
            LayerUtil.SetLayerRecursively(transform, "Default", "Player");
        }
    }

    private void OnAvatarInvisibleStateChanged()
    {
        MVAvatar mVAvatar = owner.WorldObjectOwner as MVAvatar;
        if (mVAvatar != null)
        {
            SetAvatarInvisibility(Configuration.isPlayerInvisible, mVAvatar);
        }
    }

    private void SetAvatarInvisibility(bool isInvisible, MVAvatar avatar)
    {
        if (avatar.Body.ForceHidden != isInvisible)
        {
            avatar.Body.ForceHidden = isInvisible;
            avatar.Body.BlobShadow.ForceHidden = isInvisible;
            MVAvatarRemote mVAvatarRemote = avatar as MVAvatarRemote;
            if (mVAvatarRemote != null)
            {
                CalculateRemoteAvatarUIVisibility(isInvisible, mVAvatarRemote);
            }
        }
        if (isInvisible)
        {
            Renderer[] componentsInChildren = cubeModelParent.GetComponentsInChildren<Renderer>();
            foreach (Renderer renderer in componentsInChildren)
            {
                renderer.enabled = true;
                renderer.gameObject.layer = LayerMask.NameToLayer((avatar is MVAvatarLocal) ? "Player" : "Default");
            }
            trailRenderer.enabled = Configuration.isTrailEnabled;
        }
    }

    private void OnLocalPlayerTeamChanged()
    {
        MVAvatarRemote mVAvatarRemote = owner.WorldObjectOwner as MVAvatarRemote;
        if (mVAvatarRemote != null)
        {
            CalculateRemoteAvatarUIVisibility(Configuration.isPlayerInvisible, mVAvatarRemote);
        }
    }

    private void CalculateRemoteAvatarUIVisibility(bool isInvisible, MVAvatarRemote avatar)
    {
        bool flag = MVGameControllerBase.Game.LocalPlayer.IsOnSameTeam(avatar);
        bool flag2 = isInvisible && !flag;
        AvatarUIHandlerRemote avatarUIHandlerRemote = (AvatarUIHandlerRemote)avatar.Avatar.AvatarUIHandler;
        avatarUIHandlerRemote.ForceHideUI = flag2;
        avatarUIHandlerRemote.SetShouldShowUI(!flag2);
        if (!flag2)
        {
            avatarUIHandlerRemote.SetHealthBarColor(flag);
        }
    }

    protected override void OnFire(bool isLocal)
    {
        isFiring = false;
    }

    public override void UpdateWithDirection(Vector3 dir) { }

    public override bool IsSameItemData(Dictionary<object, object> itemData)
    {
        return Configuration.name == itemData.GetValueOrDefault(CostumeData.Keys.Name, "error")
            && Configuration.health == itemData.GetValueOrDefault(CostumeData.Keys.Health, -1f)
            && Configuration.movementSpeed == itemData.GetValueOrDefault(CostumeData.Keys.MovementSpeed, -1f)
            && Configuration.trailLength == itemData.GetValueOrDefault(CostumeData.Keys.TrailLength, -1f)
            && Configuration.isPlayerInvisible == itemData.GetValueOrDefault(CostumeData.Keys.PlayerInvisible, !Configuration.isPlayerInvisible)
            && Configuration.playersCanCollide == itemData.GetValueOrDefault(CostumeData.Keys.PlayersCanCollide, !Configuration.playersCanCollide)
            && Configuration.isTrailEnabled == itemData.GetValueOrDefault(CostumeData.Keys.TrailEnabled, !Configuration.isTrailEnabled)
            && Configuration.trailColor == itemData.GetColorOrDefault(CostumeData.Keys.TrailColor, new Color(-1f, -1f, -1f));
    }

    protected override void InterruptFire()
    {
        MVAvatar mVAvatar = owner.WorldObjectOwner as MVAvatar;
        if (mVAvatar != null && Configuration.isPlayerInvisible)
        {
            SetAvatarInvisibility(isInvisible: false, mVAvatar);
        }
        MVAvatarLocal mVAvatarLocal = owner.WorldObjectOwner as MVAvatarLocal;
        if (mVAvatarLocal == null)
        {
            return;
        }
        if (Configuration.health != 100f)
        {
            mVAvatarLocal.BaseMaxHealth = 100;
        }
        if (Configuration.movementSpeed != 8f)
        {
            mVAvatarLocal.AvatarMotor.WalkSpeedBase = 8f;
        }
        if (Configuration.playersCanCollide)
        {
            MeshCollider[] componentsInChildren = cubeModelParent.GetComponentsInChildren<MeshCollider>();
            foreach (MeshCollider meshCollider in componentsInChildren)
            {
                meshCollider.enabled = false;
            }
            if (costumeTriggerCollider != null)
            {
                mVAvatarLocal.TriggingColliders.RemoveCollider(costumeTriggerCollider);
                costumeTriggerCollider.enabled = false;
            }
        }
    }

    public override void OnEnterVehicleWithWeapon() { }

    protected override void OnDestroy()
    {
        MVGameControllerBase.Game.MVPlayerContainer.OnLocalPlayerTeamChanged = (Action)Delegate.Remove(MVGameControllerBase.Game.MVPlayerContainer.OnLocalPlayerTeamChanged, new Action(OnLocalPlayerTeamChanged));
        base.OnDestroy();
    }

    protected override void InitializeAudioPlayers() { }
}
