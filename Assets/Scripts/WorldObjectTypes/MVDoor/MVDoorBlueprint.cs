using System;
using System.Collections.Generic;
using UnityEngine;

namespace WorldObjectTypes.MVDoor
{
    public class MVDoorBlueprint : MVBlueprintBase
    {
        private MVDoor doorLogic;
        private EditableCubeModelWrapper editableCubeModelWrapper;
        private MVCubeModelInstance editableCubeModel;

        public override MVWorldObjectDocumentationType DocumentationType { get => default; }
        public MVDoor DoorLogic => doorLogic;

        public MVDoorBlueprint(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
            : base(data, worldObjects)
        {
            interactionFlags |= InteractionFlags.CanRotateY | InteractionFlags.CanEdit | InteractionFlags.CanClone | InteractionFlags.HasSettings | InteractionFlags.CanUseGameCoins | InteractionFlags.CanUseLevel | InteractionFlags.CanUseStars | InteractionFlags.CanUseGameRank | InteractionFlags.CanUseRewardedAd;
        }

        public override void InitializeInventory() { }
        public override void Initialize() { }
        private void SetCubeSize() { }
        public override void OnDataUpdate() { }

        public override void Select(Color color)
        {
            editableCubeModel.Select(color);
        }

        public override void DeSelect()
        {
            editableCubeModel.DeSelect();
        }

        public override bool OnEnterObject(EditorStateMachine e) { return default; }
        public override bool OnExitObject(EditorStateMachine e) { return default; }
    }
}
