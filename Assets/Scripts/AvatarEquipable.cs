using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public class AvatarEquipable : MVEquipable
{
    private MVInteractableBase interactableLocal;
    private MVRuntimeDataVariable currentItem;
    private bool isAbleToCollectPickups = true;
    private bool isAbleToEquipWeapons = true;
    private List<AvatarItemType> nonWeaponPickups = new List<AvatarItemType>
    {
        AvatarItemType.Hand,
        AvatarItemType.CollectTheItemCollectable
    };

    public AvatarEquipable() { }

    public void Init(MVInteractableBase interactableLocal, MVRuntimeDataVariable currentItem, WorldObjectSkillDataManager skillsDataManager)
    {
        this.interactableLocal = interactableLocal;
        this.currentItem = currentItem;
        isAbleToCollectPickups = !skillsDataManager.HasSkill("UnableToCollectModifierPickups");
        isAbleToEquipWeapons = !skillsDataManager.HasSkill("UnableToEquipWeapons");
    }

    public override bool Equip(AvatarItemType type, AvatarEquipableType equipType, Dictionary<object, object> itemData, int variantID = 0) { return default; }
    private bool EquipModifier(AvatarItemType type) { return default; }
    private bool EquipPickup(AvatarItemType type, Dictionary<object, object> itemData, int variantID) { return default; }

    public override void Holster()
    {
        if (currentItem.Value is Dictionary<object, object> dictionary)
        {
            dictionary["updateItemState"] = 1;
            currentItem.Value = dictionary;
        }
    }

    public override void Unholster()
    {
        if (currentItem.Value is Dictionary<object, object> dictionary)
        {
            dictionary["updateItemState"] = 2;
            currentItem.Value = dictionary;
        }
    }

    public bool GetIsEquipped(AvatarItemType type)
    {
        Dictionary<object, object> dictionary = (Dictionary<object, object>)currentItem.Value;
        if (dictionary.ContainsKey("type") && (AvatarItemType)dictionary["type"] == type)
        {
            return true;
        }
        return false;
    }

    public void EquipSlapGun(object sender, EventArgs e)
    {
        currentItem.Value = new Dictionary<object, object> { { "type", 65 } };
    }

    public override void Unequip()
    {
        Equip(AvatarItemType.Hand, AvatarEquipableType.Weapon, null);
    }
}
