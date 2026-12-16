using System;
using System.Collections.Generic;
using Assets.Scripts.WorldObjectTypes.EditablePickupItem;

namespace Assets.Scripts.WorldObjectTypes.Costume
{
    public class MVCostumeBaseBlueprint : MVEditablePickupItemBaseBlueprint
    {
        public override MVWorldObjectDocumentationType DocumentationType => MVWorldObjectDocumentationType.Costume;

        public MVCostumeBaseBlueprint(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(Dictionary<int, MVWorldObjectClient>)) { }

        public override void OnEndEditing() { }
    }
}
