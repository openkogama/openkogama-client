using UnityEngine;
using System;
using System.Collections.Generic;
using Assets.Scripts.WorldObjectTypes.EditablePickupItem;

namespace Assets.Scripts.WorldObjectTypes.MeleeWeapon
{
    public class MVMeleeWeaponBaseBlueprint : MVEditablePickupItemBaseBlueprint
    {
        public const int LegacySwordVariantId = 1;

        public override MVWorldObjectDocumentationType DocumentationType => MVWorldObjectDocumentationType.MeleeWeapon;

        public MVMeleeWeaponBaseBlueprint(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
            : base(data, worldObjects)
        {
        }

        public override void OnEndEditing()
        {
            Transform cubeModelTransform = editableCubeModel.Transform;
            cubeModelTransform.SetParent(cubeModelBaseParent);
            Bounds bounds = editableCubeModel.GetBounds();
            float y = editableCubeModel.Transform.lossyScale.y;
            cubeModelTransform.localPosition = new Vector3(-0.16f, -(bounds.extents.y * y * 0.75f), -0.16f);
            cubeModelTransform.localRotation = Quaternion.identity;
            cubeModelTransform.localScale = Vector3.one * CubeModelScale;
        }
    }
}
