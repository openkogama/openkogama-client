using System;
using System.Collections.Generic;
using MV.Common;

public class VehicleEquipable : MVEquipable
{
    private MVInteractableBase interactableLocal;
    private MVRuntimeDataVariable currentItem;

    public VehicleEquipable() { }

    public void Init(MVInteractableBase interactableLocal, MVRuntimeDataVariable currentItem)
    {
        this.interactableLocal = interactableLocal;
        this.currentItem = currentItem;
    }

    public override bool Equip(AvatarItemType type, AvatarEquipableType equipType, Dictionary<object, object> itemData, int variantID = 0) { return default; }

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

    public override void Unequip()
    {
        currentItem.Value = new Dictionary<object, object>();
    }
}
