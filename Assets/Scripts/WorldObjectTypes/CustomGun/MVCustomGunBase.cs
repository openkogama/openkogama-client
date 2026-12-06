using System;
using System.Collections.Generic;
using Assets.Scripts.WorldObjectTypes.EditablePickupItem;
using MV.WorldObject;

namespace Assets.Scripts.WorldObjectTypes.CustomGun
{
    internal class MVCustomGunBase : MVEditablePickupItemBase
    {
        public MVCustomGunBase(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
            : base(data, worldObjects)
        {
            Dictionary<object, object> dictionary = (Dictionary<object, object>)data[WorldObjectDataParameters.Data];
            if (!dictionary.ContainsKey("itemData"))
            {
                dictionary.Add("itemData", CustomGunData.DefaultItemData());
            }
        }

        public override ValueTuple<IntVector, IntVector> GetEditPoints()
        {
            return (new IntVector(-9, -5, -10), new IntVector(8, 11, 30));
        }
    }
}
