using System;
using System.Collections.Generic;
using Assets.Scripts.WorldObjectTypes.EditablePickupItem;
using MV.WorldObject;

namespace Assets.Scripts.WorldObjectTypes.MeleeWeapon
{
    public class MVMeleeWeaponBase : MVEditablePickupItemBase
    {
        public MVMeleeWeaponBase(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
            : base(data, worldObjects)
        {
            Dictionary<object, object> dictionary = (Dictionary<object, object>)data[WorldObjectDataParameters.Data];
            if (!dictionary.ContainsKey("itemData"))
            {
                dictionary.Add("itemData", MeleeWeaponData.DefaultItemData());
            }
        }

        public override ValueTuple<IntVector, IntVector> GetEditPoints()
        {
            return (new IntVector(-4, -4, -2), new IntVector(5, 16, 7));
        }
    }
}
