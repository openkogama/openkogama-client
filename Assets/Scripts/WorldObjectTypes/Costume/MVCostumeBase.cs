using System;
using System.Collections.Generic;
using Assets.Scripts.WorldObjectTypes.EditablePickupItem;
using MV.WorldObject;

namespace Assets.Scripts.WorldObjectTypes.Costume
{
    public class MVCostumeBase : MVEditablePickupItemBase
    {
        public MVCostumeBase(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
            : base(data, worldObjects)
        {
            Dictionary<object, object> dictionary = (Dictionary<object, object>)data[WorldObjectDataParameters.Data];
            if (!dictionary.ContainsKey("itemData"))
            {
                dictionary.Add("itemData", CostumeData.DefaultItemData());
            }
        }

        public override ValueTuple<IntVector, IntVector> GetEditPoints()
        {
            return (new IntVector(-15, -4, -16), new IntVector(10, 22, 9));
        }
    }
}
