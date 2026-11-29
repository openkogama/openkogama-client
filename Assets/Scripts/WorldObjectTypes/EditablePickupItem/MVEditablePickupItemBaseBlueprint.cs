using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.WorldObjectTypes.EditablePickupItem
{
    public abstract class MVEditablePickupItemBaseBlueprint : MVBlueprintBase
    {
        public const string ItemBaseKey = "ItemBase";
        public const string ItemCubeModelKey = "ItemCubeModel";
        protected MVEditablePickupItemBase itemBase;
        protected EditableCubeModelWrapper editableCubeModelWrapper;
        protected MVCubeModelInstance editableCubeModel;
        protected Transform cubeModelBaseParent;
        private int cubeModelId;
        private int cubeModelPid;

        public MVEditablePickupItemBase ItemBase { get => default; }
        public int CubeModelId { get => default; }
        public int CubeModelPid { get => default; }
        protected virtual float CubeModelScale { get => default; }

        public MVEditablePickupItemBaseBlueprint(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(Dictionary<int, MVWorldObjectClient>)) { }

        public override void InitializeInventory() { }
        public override void Initialize() { }
        public virtual void OnStartEditing() { }
        public virtual void OnEndEditing() { }
        public override void OnDataUpdate() { }
        protected void ToggleCubeModelColliders(bool state) { }
        public override void Select(Color color) { }
        public override void DeSelect() { }
        public override bool OnEnterObject(EditorStateMachine e) { return default; }
        public override bool OnExitObject(EditorStateMachine e) { return default; }
        protected virtual void SetCubeSize() { }
    }
}
