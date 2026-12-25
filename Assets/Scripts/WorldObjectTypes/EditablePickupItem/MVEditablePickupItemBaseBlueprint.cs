using MV.WorldObject;
using System.Collections;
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

        public override void InitializeInventory()
        {
            base.InitializeInventory();
            itemBase = (MVEditablePickupItemBase)GetChild(ItemBaseKey);
        }

        public override void Initialize()
        {
            base.Initialize();
            itemBase = (MVEditablePickupItemBase)GetChild(ItemBaseKey);
            itemBase.Transform.localPosition = Vector3.zero;
            cubeModelBaseParent = itemBase.BaseObject.CubeModelParent;
            MVCubeModelInstance cubeModelInstance = (MVCubeModelInstance)GetChild(ItemCubeModelKey);
            cubeModelInstance.Visible = true;
            ValueTuple<IntVector, IntVector> editPoints = itemBase.GetEditPoints();
            editableCubeModelWrapper = new EditableCubeModelWrapper(cubeModelInstance, editPoints.Item1, editPoints.Item2, 10);
            editableCubeModel = editableCubeModelWrapper.CubeModel;
            cubeModelId = editableCubeModel.Id;
            cubeModelPid = editableCubeModel.Pid;
            OnEndEditing();
            SetCubeSize();
            editableCubeModel.EnableCulling();
            ToggleCubeModelColliders(false);
            itemBase.BaseObject.PickupItem.InitializeOriginalMaterials();
            Dictionary<object, object> itemData = (Dictionary<object, object>)itemBase.Data[MVPickupItemBase.ItemDataKey];
            itemData[EditablePickupItemData.Keys.CubeModelId] = editableCubeModel.Id;
            itemBase.InteractionFlags |= InteractionFlags.SelectionRequiresEditGroup | InteractionFlags.NotUserTransformable;
            editableCubeModel.InteractionFlags |= InteractionFlags.SelectionRequiresEditGroup | InteractionFlags.NotUserTransformable;
            itemBase.UpdateUseInteractor(Data);
        }

        public virtual void OnStartEditing()
        {
            Transform cubeModelTransform = editableCubeModel.Transform;
            cubeModelTransform.SetParent(transform);
            cubeModelTransform.localPosition = new Vector3(0f, -1f, 0f);
            cubeModelTransform.localRotation = Quaternion.identity;
            cubeModelTransform.localScale = Vector3.one * CubeModelScale;
        }

        public virtual void OnEndEditing()
        {
            Transform cubeModelTransform = editableCubeModel.Transform;
            cubeModelTransform.SetParent(cubeModelBaseParent);
            cubeModelTransform.localPosition = Vector3.zero;
            cubeModelTransform.localRotation = Quaternion.identity;
            cubeModelTransform.localScale = Vector3.one * CubeModelScale;
        }

        public override void OnDataUpdate()
        {
            base.OnDataUpdate();
            itemBase.OnDataUpdate();
        }

        protected void ToggleCubeModelColliders(bool state)
        {
            foreach (KeyValuePair<IntVector, ChunkInstances.ChunkInstanceVariables> item in (IEnumerable)editableCubeModel.ChunkInstances)
            {
                BoxCollider collider = item.Value.collider;
                collider.enabled = state;
                collider.isTrigger = true;
            }
        }

        public override void Select(Color color)
        {
            itemBase.Select(color);
        }

        public override void DeSelect()
        {
            itemBase.DeSelect();
        }

        public override bool OnEnterObject(EditorStateMachine e)
        {
            itemBase.BaseObject.Collider.gameObject.SetActive(value: false);
            ToggleCubeModelColliders(true);
            OnStartEditing();
            return editableCubeModelWrapper.OnEnterObject(e);
        }

        public override bool OnExitObject(EditorStateMachine e)
        {
            itemBase.BaseObject.Collider.gameObject.SetActive(value: true);
            ToggleCubeModelColliders(false);
            OnEndEditing();
            SetCubeSize();
            return editableCubeModelWrapper.OnExitObject(e);
        }

        protected virtual void SetCubeSize()
        {
            Vector3 extents = editableCubeModel.GetBounds().extents;
            float num = Mathf.Max(extents.x, extents.y, extents.z) * 1.2f;
            float num2 = editableCubeModel.Transform.lossyScale.x * num;
            itemBase.BaseObject.Collider.transform.localScale = new Vector3(num2, num2, num2) * 2f;
            itemBase.SetLocalBounds();
        }
    }
}
