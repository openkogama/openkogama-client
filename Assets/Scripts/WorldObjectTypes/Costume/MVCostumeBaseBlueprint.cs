using UnityEngine;
using System;
using System.Collections.Generic;
using Assets.Scripts.WorldObjectTypes.EditablePickupItem;

namespace Assets.Scripts.WorldObjectTypes.Costume
{
    public class MVCostumeBaseBlueprint : MVEditablePickupItemBaseBlueprint
    {
        public override MVWorldObjectDocumentationType DocumentationType => MVWorldObjectDocumentationType.Costume;

        public MVCostumeBaseBlueprint(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
            : base(data, worldObjects)
        {
        }

        public override void OnEndEditing()
        {
            Transform cubeModelTransform = editableCubeModel.Transform;
            cubeModelTransform.SetParent(cubeModelBaseParent, true);
            Vector3 extents = editableCubeModel.GetBounds().extents;
            Vector3 lossyScale = editableCubeModel.Transform.lossyScale;
            cubeModelTransform.localPosition = new Vector3(extents.x * lossyScale.x * 0.5f, -(extents.y * lossyScale.y) * 0.75f, extents.z * lossyScale.z * 0.6667f);
            cubeModelTransform.localRotation = Quaternion.identity;
            cubeModelTransform.localScale = Vector3.one * CubeModelScale;
        }
    }
}
