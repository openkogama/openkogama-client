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
        private int cubeModelId = -1;
        private int cubeModelPid = -1;

        public MVEditablePickupItemBase ItemBase => itemBase;
        public int CubeModelId => cubeModelId;
        public int CubeModelPid => cubeModelPid;
        protected virtual float CubeModelScale => 0.3f;

        public MVEditablePickupItemBaseBlueprint(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
            : base(data, worldObjects)
        {
            interactionFlags |= InteractionFlags.CanRotateY | InteractionFlags.CanEdit | InteractionFlags.CanClone | InteractionFlags.HasSettings | InteractionFlags.CanUseGameCoins | InteractionFlags.CanUseLevel | InteractionFlags.CanUseGameRank | InteractionFlags.CanUseRewardedAd;
        }

        public override void InitializeInventory() { }
        public override void Initialize() { }
        public virtual void OnStartEditing() { }
        public virtual void OnEndEditing() { }

        public override void OnDataUpdate()
        {
            base.OnDataUpdate();
            itemBase.OnDataUpdate();
        }

        protected void ToggleCubeModelColliders(bool state) { }

        public override void Select(Color color)
        {
            itemBase.Select(color);
        }

        public override void DeSelect()
        {
            itemBase.DeSelect();
        }

        public override bool OnEnterObject(EditorStateMachine e) { return default; }
        public override bool OnExitObject(EditorStateMachine e) { return default; }
        protected virtual void SetCubeSize() { }
    }
}
