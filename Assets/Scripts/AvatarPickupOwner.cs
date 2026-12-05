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

    protected override void SetupItemTransform() { }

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

    public void HandlePointWeapon() { }
    public void HandlePointWeaponOnlyNetworked() { }
    public void HandleSetHandEquippableItem(bool value) { }
}
