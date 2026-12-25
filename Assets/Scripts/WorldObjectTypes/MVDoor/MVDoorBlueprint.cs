using Assets.Scripts.WorldObjectTypes.MVDoor;
using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;

namespace WorldObjectTypes.MVDoor
{
    public class MVDoorBlueprint : MVBlueprintBase
    {
        private MVDoor doorLogic;
        private EditableCubeModelWrapper editableCubeModelWrapper;
        private MVCubeModelInstance editableCubeModel;

        public override MVWorldObjectDocumentationType DocumentationType => doorLogic.DoorConfig.docType;
        public MVDoor DoorLogic => doorLogic;

        public MVDoorBlueprint(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
            : base(data, worldObjects)
        {
            interactionFlags |= InteractionFlags.CanRotateY | InteractionFlags.CanEdit | InteractionFlags.CanClone | InteractionFlags.HasSettings | InteractionFlags.CanUseGameCoins | InteractionFlags.CanUseLevel | InteractionFlags.CanUseStars | InteractionFlags.CanUseGameRank | InteractionFlags.CanUseRewardedAd;
        }

        public override void InitializeInventory()
        {
            base.InitializeInventory();
            doorLogic = (MVDoor)GetChild("DoorLogic");
        }

        public override void Initialize()
        {
            base.Initialize();
            doorLogic = (MVDoor)GetChild("DoorLogic");
            doorLogic.DoorBlueprint = this;
            DoorType doorType = doorLogic.DoorType;
            doorLogic.Transform.localPosition = Vector3.zero;
            MVCubeModelInstance mVCubeModelInstance = (MVCubeModelInstance)GetChild("DoorCubeModel");
            mVCubeModelInstance.Visible = true;
            ValueTuple<IntVector, IntVector> editPoints = DoorData.GetEditPoints(doorType);
            editableCubeModelWrapper = new EditableCubeModelWrapper(mVCubeModelInstance, editPoints.Item1, editPoints.Item2, 20);
            editableCubeModel = editableCubeModelWrapper.CubeModel;
            doorLogic.doorModelInstance = editableCubeModel;
            Transform animationRoot = doorLogic.DoorObject.animationRoot;
            editableCubeModel.Transform.SetParent(animationRoot);
            editableCubeModel.Transform.localPosition = DoorData.GetCubeModelLocalPosition(doorType, animationRoot);
            editableCubeModel.EnableCulling();
            doorLogic.InteractionFlags |= InteractionFlags.SelectionRequiresEditGroup | InteractionFlags.NotUserTransformable;
            editableCubeModel.InteractionFlags |= InteractionFlags.SelectionRequiresEditGroup | InteractionFlags.NotUserTransformable;
            doorLogic.SetUseInteractorData(Data);
            doorLogic.UpdateUseInteractor();
            doorLogic.DoorObject.cube.SetParent(editableCubeModel.Transform, worldPositionStays: false);
            SetCubeSize();
        }

        private void SetCubeSize()
        {
            Bounds bounds = editableCubeModel.GetBounds();
            Transform cube = doorLogic.DoorObject.cube;
            cube.localPosition = bounds.center;
            MeshFilter component = cube.GetComponent<MeshFilter>();
            component.mesh.Clear();
            SharedCubeFunctions.AddCubeMesh(component.mesh, editableCubeModel.GetCorners(bounds), insideOut: false);
        }

        public override void OnDataUpdate()
        {
            MapDataToFields();
            doorLogic.SetUseInteractorData(Data);
            doorLogic.UpdateUseInteractor();
        }

        public override void Select(Color color)
        {
            editableCubeModel.Select(color);
        }

        public override void DeSelect()
        {
            editableCubeModel.DeSelect();
        }

        public override bool OnEnterObject(EditorStateMachine e)
        {
            doorLogic.DoorObject.cube.gameObject.SetActive(value: false);
            return editableCubeModelWrapper.OnEnterObject(e);
        }

        public override bool OnExitObject(EditorStateMachine e)
        {
            SetCubeSize();
            doorLogic.DoorObject.cube.gameObject.SetActive(value: true);
            return editableCubeModelWrapper.OnExitObject(e);
        }
    }
}
