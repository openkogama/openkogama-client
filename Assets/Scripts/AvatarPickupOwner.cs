using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;
using Object = UnityEngine.Object;

public class AvatarPickupOwner : MVPickupOwner
{
    private MVAvatar mvAvatar;
    private bool hasUnlimitedAmmo;

    public override HashSet<int> IgnoreWOIDs
    {
        get
        {
            HashSet<int> ignoreWOIDs = base.IgnoreWOIDs;
            if (AdditionalIgnoreWOIDS != null)
            {
                ignoreWOIDs.UnionWith(AdditionalIgnoreWOIDS);
            }
            return ignoreWOIDs;
        }
    }

    public HashSet<int> AdditionalIgnoreWOIDS { private get; set; }

    public AvatarPickupOwner() { }

    public void Init(MVRuntimeDataVariable currentItemRuntimeDataVariable, MVRuntimeDataVariable isFiringRuntimeDataVariable, MVAvatar mvAvatar, WorldObjectSkillDataManager skillsDataManager)
    {
        this.mvAvatar = mvAvatar;
        Init(currentItemRuntimeDataVariable, isFiringRuntimeDataVariable);
        InitSkills(skillsDataManager);
        InitializeSettings(hasUnlimitedAmmo);
    }

    private void InitSkills(WorldObjectSkillDataManager skillDataManager)
    {
        if (skillDataManager != null && skillDataManager.HasSkill("EndlessAmmo"))
        {
            hasUnlimitedAmmo = true;
        }
    }

    protected override void SetupItemTransform()
    {
        if (mvAvatar.Body == null)
        {
            currentItem.transform.parent = gameObject.transform;
            currentItem.transform.localPosition = new Vector3(0f, 0.6f, 0f);
            currentItem.transform.localRotation = Quaternion.identity;
            currentItem.OnEquip();
            return;
        }
        currentItem.transform.SetParent(mvAvatar.Body.BodyData.GetPartBone(BodyData.PartIndex.Torso), worldPositionStays: false);
        currentItem.transform.localPosition = new Vector3(0f, 0.25f, 0f);
        currentItem.transform.localRotation = Quaternion.identity;
        MVAvatarRemote mVAvatarRemote = mvAvatar as MVAvatarRemote;
        if (mVAvatarRemote == null)
        {
            currentItem.OnEquip();
        }
        if (currentItem.ThirdPersonGunMode || (mVAvatarRemote != null && currentItem.IsHandEquippable))
        {
            currentItem.EquipToHand(mvAvatar.Body.BodyData.GetPartBone(BodyData.PartIndex.RArm));
        }
        if (mVAvatarRemote != null)
        {
            currentItem.OnEquip();
        }
    }

    protected override void Unequip()
    {
        if (!(currentItem == null))
        {
            currentItem.OnUnequip();
            if (currentItem.Type != AvatarItemType.LaserPointer)
            {
                Object.Destroy(currentItem.gameObject);
            }
            currentItem = null;
            if (onUnequipItem != null)
            {
                onUnequipItem(null);
            }
        }
    }

    public void HandlePointing(bool inputFire)
    {
        if (inputFire && (currentItem.Type == AvatarItemType.Hand || currentItem.IsHolstered))
        {
            ((AvatarLimbManagerLocal)mvAvatar.LimbManager).StartPointing();
        }
    }

    public void HandlePointWeapon()
    {
        ((AvatarLimbManagerLocal)mvAvatar.LimbManager).StartPointingWeapon();
        Transform partBone = mvAvatar.Body.BodyData.GetPartBone(BodyData.PartIndex.RArm);
        if (currentItem.transform.parent != partBone)
        {
            currentItem.transform.SetParent(partBone, worldPositionStays: false);
            currentItem.transform.localPosition = new Vector3(-0.1f, 0.3f, 0.7f);
            currentItem.transform.localRotation = Quaternion.Euler(205f, -90f, 102f);
        }
    }

    public void HandlePointWeaponOnlyNetworked()
    {
        ((AvatarLimbManagerLocal)mvAvatar.LimbManager).StartPointingWeaponOnlyNetworked();
    }

    public void HandleSetHandEquippableItem(bool value)
    {
        ((AvatarLimbManagerLocal)mvAvatar.LimbManager).SetHandEquippableItem(value);
    }
}
