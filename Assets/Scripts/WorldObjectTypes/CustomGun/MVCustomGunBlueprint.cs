using Assets.UGUI.Desktop.Scripts.Shared.CubeModeling;
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.WorldObjectTypes.EditablePickupItem;
using RTG;
using MV.WorldObject;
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

        public override void Initialize()
        {
            base.Initialize();
            Dictionary<object, object> hashtable = (Dictionary<object, object>)itemBase.Data["itemData"];
            muzzlePoint = UnityEngine.Object.Instantiate(PrefabPool.Instance.MuzzleEditNodePrefab);
            muzzlePoint.transform.SetParent(editableCubeModel.Transform, worldPositionStays: true);
            muzzlePoint.transform.localPosition = hashtable.GetVector3OrDefault(CustomGunData.Keys.MuzzlePosition);
            muzzlePoint.transform.localRotation = Quaternion.Euler(hashtable.GetVector3OrDefault(CustomGunData.Keys.MuzzleDirection));
            muzzlePoint.SetActive(value: false);
            MonoSingleton<RTGApp>.Get.enabled = true;
            transformGizmo = MonoSingleton<RTGizmosEngine>.Get.CreateObjectUniversalGizmo();
            transformGizmo.SetTargetObject(muzzlePoint);
            transformGizmo.Gizmo.UniversalGizmo.SetMvVertexSnapTargetObjects(new List<GameObject> { muzzlePoint });
            transformGizmo.SetTransformSpace(GizmoSpace.Global);
            transformGizmo.SetCanAffectScale(affectScale: false);
            transformGizmo.Gizmo.SetEnabled(enabled: false);
            MonoSingleton<RTGApp>.Get.enabled = false;
        }

        protected override void SetCubeSize()
        {
            Bounds bounds = editableCubeModel.GetBounds();
            float num = Mathf.Max(bounds.extents.x, bounds.extents.z) + 2f;
            float num2 = Mathf.Min(bounds.extents.y + 4f, num);
            float x = editableCubeModel.Transform.lossyScale.x;
            itemBase.BaseObject.Collider.transform.localScale = new Vector3(x * num, x * num2, x * num) * 2f;
            itemBase.SetLocalBounds();
        }

        public override bool OnEnterObject(EditorStateMachine e)
        {
            bool muzzleEditMode = e.MuzzleEditMode;
            itemBase.BaseObject.Collider.gameObject.SetActive(value: false);
            ToggleCubeModelColliders(!muzzleEditMode);
            OnStartEditing();
            if (muzzleEditMode)
            {
                EnterMuzzleEdit();
            }
            return editableCubeModelWrapper.OnEnterObject(e);
        }

        public override void OnEndEditing()
        {
            Transform transform = editableCubeModel.Transform;
            transform.SetParent(cubeModelBaseParent, worldPositionStays: true);
            Vector3 center = editableCubeModel.GetBounds().center;
            Vector3 lossyScale = editableCubeModel.Transform.lossyScale;
            transform.localPosition = new Vector3(0f - center.x * lossyScale.x, (0f - center.y * lossyScale.y) * 0.75f, (0f - center.z * lossyScale.z) * 0.85f);
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one * CubeModelScale;
            EndMuzzleEdit();
        }

        private void EnterMuzzleEdit()
        {
            MonoSingleton<RTGApp>.Get.enabled = true;
            muzzlePoint.SetActive(value: true);
            transformGizmo.Gizmo.SetEnabled(enabled: true);
            transformGizmo.RefreshPositionAndRotation();
            if (muzzleBoundCheckRoutine != null)
            {
                Coroutines.Stop(muzzleBoundCheckRoutine);
            }
            muzzleBoundCheckRoutine = MuzzleBoundCheckRoutine();
            Coroutines.Start(muzzleBoundCheckRoutine);
            CubeModelEditResetPosition.OnResetPosition += ResetMuzzlePosition;
            CubeModelEditResetRotation.OnResetRotation += ResetMuzzleRotation;
        }

        private void EndMuzzleEdit()
        {
            if (muzzlePoint == null)
            {
                return;
            }
            Dictionary<object, object> dictionary = new Dictionary<object, object>((Dictionary<object, object>)itemBase.Data["itemData"]);
            dictionary[CustomGunData.Keys.MuzzlePosition] = muzzlePoint.transform.localPosition.ToFloatArray();
            dictionary[CustomGunData.Keys.MuzzleDirection] = muzzlePoint.transform.localRotation.eulerAngles.ToFloatArray();
            Dictionary<object, object> woData = new Dictionary<object, object> { { "itemData", dictionary } };
            itemBase.PartialUpdateWOData(woData);
            MVGameControllerBase.OperationRequests.UpdateWorldObjectDataPartial(itemBase.Id, woData);
            transformGizmo.Gizmo.SetEnabled(enabled: false);
            muzzlePoint.SetActive(value: false);
            MonoSingleton<RTGApp>.Get.enabled = false;
            if (muzzleBoundCheckRoutine != null)
            {
                Coroutines.Stop(muzzleBoundCheckRoutine);
            }
            muzzleBoundCheckRoutine = null;
            CubeModelEditResetPosition.OnResetPosition -= ResetMuzzlePosition;
            CubeModelEditResetRotation.OnResetRotation -= ResetMuzzleRotation;
        }

        private void ResetMuzzlePosition()
        {
            if (muzzlePoint == null)
            {
                return;
            }
            Vector3 vector = CustomGunData.DefaultVector3(CustomGunData.Keys.MuzzlePosition);
            Dictionary<object, object> dictionary = new Dictionary<object, object>((Dictionary<object, object>)itemBase.Data["itemData"]);
            dictionary[CustomGunData.Keys.MuzzlePosition] = vector.ToFloatArray();
            muzzlePoint.transform.localPosition = vector;
            transformGizmo.RefreshPositionAndRotation();
        }

        private void ResetMuzzleRotation()
        {
            if (muzzlePoint == null)
            {
                return;
            }
            Vector3 vector = CustomGunData.DefaultVector3(CustomGunData.Keys.MuzzleDirection);
            Dictionary<object, object> dictionary = new Dictionary<object, object>((Dictionary<object, object>)itemBase.Data["itemData"]);
            dictionary[CustomGunData.Keys.MuzzleDirection] = vector.ToFloatArray();
            muzzlePoint.transform.localRotation = Quaternion.Euler(vector);
            transformGizmo.RefreshPositionAndRotation();
        }

        private IEnumerator MuzzleBoundCheckRoutine()
        {
            ValueTuple<IntVector, IntVector> editPoints = CustomGunData.GetEditPoints();
            Vector3 max = new Vector3(editPoints.Item2.x, editPoints.Item2.y, editPoints.Item2.z);
            Vector3 min = new Vector3(editPoints.Item1.x, editPoints.Item1.y, editPoints.Item1.z);
            while (true)
            {
                if (muzzlePoint.transform.localPosition.x > max.x)
                {
                    SetMuzzlePointPosition(new Vector3(max.x - Offset, muzzlePoint.transform.localPosition.y, muzzlePoint.transform.localPosition.z));
                }
                if (muzzlePoint.transform.localPosition.x < min.x)
                {
                    SetMuzzlePointPosition(new Vector3(min.x + Offset, muzzlePoint.transform.localPosition.y, muzzlePoint.transform.localPosition.z));
                }
                if (muzzlePoint.transform.localPosition.y > max.y)
                {
                    SetMuzzlePointPosition(new Vector3(muzzlePoint.transform.localPosition.x, max.y - Offset, muzzlePoint.transform.localPosition.z));
                }
                if (muzzlePoint.transform.localPosition.y < min.y)
                {
                    SetMuzzlePointPosition(new Vector3(muzzlePoint.transform.localPosition.x, min.y + Offset, muzzlePoint.transform.localPosition.z));
                }
                if (muzzlePoint.transform.localPosition.z > max.z)
                {
                    SetMuzzlePointPosition(new Vector3(muzzlePoint.transform.localPosition.x, muzzlePoint.transform.localPosition.y, max.z - Offset));
                }
                if (muzzlePoint.transform.localPosition.z < min.z)
                {
                    SetMuzzlePointPosition(new Vector3(muzzlePoint.transform.localPosition.x, muzzlePoint.transform.localPosition.y, min.z + Offset));
                }
                yield return null;
            }
        }

        private void SetMuzzlePointPosition(Vector3 pos)
        {
            muzzlePoint.transform.localPosition = pos;
            transformGizmo.RefreshPosition();
        }
    }
}
