using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.WorldObjectTypes.EditablePickupItem;
using RTG;
using UnityEngine;

namespace Assets.Scripts.WorldObjectTypes.CustomGun
{
    internal class MVCustomGunBlueprint : MVEditablePickupItemBaseBlueprint
    {
        private const float Offset = 0.01f;
        private GameObject muzzlePoint;
        private ObjectTransformGizmo transformGizmo;
        private IEnumerator muzzleBoundCheckRoutine;

        protected override float CubeModelScale => 0.2f;
        public override MVWorldObjectDocumentationType DocumentationType => MVWorldObjectDocumentationType.CustomGun;

        public MVCustomGunBlueprint(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
            : base(data, worldObjects)
        {
            interactionFlags |= InteractionFlags.CanEditMuzzle;
        }

        public override void Initialize() { }
        protected override void SetCubeSize() { }
        public override bool OnEnterObject(EditorStateMachine e) { return default; }
        public override void OnEndEditing() { }
        private void EnterMuzzleEdit() { }
        private void EndMuzzleEdit() { }
        private void ResetMuzzlePosition() { }
        private void ResetMuzzleRotation() { }
        private IEnumerator MuzzleBoundCheckRoutine() { return default; }
        private void SetMuzzlePointPosition(Vector3 pos) { }
    }
}
