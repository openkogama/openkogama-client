using MV.WorldObject.Subscription;
using MV.Common;
using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UGUI.Desktop.Scripts.EditMode.Gizmo
{
    public class GizmoMenuNg : MonoBehaviour
    {
        [SerializeField]
        private RectTransform rectTransform;
        [SerializeField]
        private GizmoButton xzTranslate;
        [SerializeField]
        private GizmoButton yTranslate;
        [SerializeField]
        private Transform rotationMenu;
        [SerializeField]
        private Transform resetRotationButton;
        [SerializeField]
        private GizmoRotationButtonHolderNg xRotationHolder;
        [SerializeField]
        private GizmoRotationButtonHolderNg yRotationHolder;
        [SerializeField]
        private GizmoRotationButtonHolderNg zRotationHolder;
        [SerializeField]
        private bool useRotationTexts;
        [SerializeField]
        private UnityEngine.UI.Text xRotationText;
        [SerializeField]
        private UnityEngine.UI.Text yRotationText;
        [SerializeField]
        private UnityEngine.UI.Text zRotationText;
        [SerializeField]
        private GamePassesTextBubble memberToRotate;
        private readonly HashSet<GizmoAction> subscriberActions = new HashSet<GizmoAction>();
        private Vector3 worldPosition;
        private int woID;
        private EditorStateMachine editorStateMachine;
        private MVWorldObjectClient worldObjectClient;
        private bool isSubscriber;
        private bool objectLocked;
        private readonly HashSet<WorldObjectType> xyzLockedItems = new HashSet<WorldObjectType>();

        public GizmoMenuNg() { }

        public void Initialize(int id, Vector3 wp, EditorStateMachine esm)
        {
            woID = id;
            editorStateMachine = esm;
            worldPosition = wp;
            Setup();
            SetToScreenPoint();
        }

        private void Update()
        {
            SetToScreenPoint();
            HandleCloningHotkey();
        }

        private void Setup()
        {
            isSubscriber = MVGameControllerBase.Game.LocalPlayer.SubscriptionRules.HasBenefit(SubscriptionBenefit.XPBoost) || MVGameControllerBase.Game.Region == Region.friends;
            MVGameControllerBase.OnJoinStateChanged = (Action<MVJoinState>)Delegate.Combine(MVGameControllerBase.OnJoinStateChanged, new Action<MVJoinState>(OnJoinChanged));
            worldObjectClient = MVGameControllerBase.WOCM.GetWorldObjectClient(woID);
            objectLocked = xyzLockedItems.Contains(worldObjectClient.WorldObjectType);
            worldObjectClient.DrawTransformGizmo();
            if (useRotationTexts)
            {
                xRotationText.gameObject.SetActive(true);
                yRotationText.gameObject.SetActive(true);
                zRotationText.gameObject.SetActive(true);
            }
            UpdateRotationText();
            MVGameControllerBase.WOCM.SubscribeWODestroyedEvent(woID, PopWoDestroyed);
            MVGameControllerBase.LocalPlayer.SpawnRolesManager.OnSpawnRoleActivated += OnSpawnRoleActivated;
            bool canRotateX = worldObjectClient.HasInteractionFlag(InteractionFlags.CanRotateX);
            bool unlockRotateX = worldObjectClient.HasInteractionFlag(InteractionFlags.UnlockRotateX);
            bool canRotateY = worldObjectClient.HasInteractionFlag(InteractionFlags.CanRotateY);
            bool lockRotateY = worldObjectClient.HasInteractionFlag(InteractionFlags.LockRotateY);
            bool canRotateZ = worldObjectClient.HasInteractionFlag(InteractionFlags.CanRotateZ);
            bool unlockRotateZ = worldObjectClient.HasInteractionFlag(InteractionFlags.UnlockRotateZ);
            rotationMenu.gameObject.SetActive(canRotateX || canRotateY || canRotateZ);
            xRotationHolder.Setup(canRotateX, objectLocked && !unlockRotateX);
            yRotationHolder.Setup(canRotateY, objectLocked && lockRotateY);
            zRotationHolder.Setup(canRotateZ, objectLocked && !unlockRotateZ);
            if (!unlockRotateX)
            {
                subscriberActions.Add(GizmoAction.RotateStepX);
                subscriberActions.Add(GizmoAction.RotateStepXRight);
                subscriberActions.Add(GizmoAction.FlipX);
            }
            if (!unlockRotateZ)
            {
                subscriberActions.Add(GizmoAction.RotateStepZ);
                subscriberActions.Add(GizmoAction.RotateStepZRight);
                subscriberActions.Add(GizmoAction.FlipZ);
            }
            if (lockRotateY)
            {
                subscriberActions.Add(GizmoAction.RotateStepY);
                subscriberActions.Add(GizmoAction.RotateStepYRight);
                subscriberActions.Add(GizmoAction.FlipY);
            }
            bool removeResetRotation = worldObjectClient.HasInteractionFlag(InteractionFlags.RemoveResetRotation);
            resetRotationButton.gameObject.SetActive(!removeResetRotation && (canRotateX || canRotateY || canRotateZ));
            bool canTranslateXZ = !worldObjectClient.HasInteractionFlag(InteractionFlags.NotTranslatbleXZ);
            xzTranslate.gameObject.SetActive(canTranslateXZ);
            bool canTranslateY = !worldObjectClient.HasInteractionFlag(InteractionFlags.NotTranslatbleY);
            yTranslate.gameObject.SetActive(canTranslateY);
        }

        private void OnSpawnRoleActivated(int obj)
        {
            Pop();
        }

        private void OnJoinChanged(MVJoinState obj)
        {
            isSubscriber = MVGameControllerBase.Game.LocalPlayer.SubscriptionRules.HasBenefit(SubscriptionBenefit.XPBoost) || MVGameControllerBase.Game.Region == Region.friends;
        }

        private void SetToScreenPoint()
        {
            Vector3 position = MVGameControllerBase.MainCameraManager.MainCamera.WorldToScreenPoint(worldPosition);
            rectTransform.transform.position = position;
        }

        private void HandleCloningHotkey()
        {
            if (Input.GetKeyUp(KeyCode.Q))
            {
                if (CanClone())
                {
                    Clone();
                }
                else if (CanCloneRoot())
                {
                    CloneRoot();
                }
            }
        }

        public void Pop()
        {
            if (gameObject != null)
            {
                ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack handler, BaseEventData data) =>
                {
                    handler.PopGroups(UIGroupFlags.GameObjectUI);
                });
            }
        }

        private void OnDestroy()
        {
            MVGameControllerBase.WOCM.UnsubscribeWODestroyedEvent(woID, PopWoDestroyed);
            MVGameControllerBase.OnJoinStateChanged = (Action<MVJoinState>)Delegate.Remove(MVGameControllerBase.OnJoinStateChanged, new Action<MVJoinState>(OnJoinChanged));
            MVGameControllerBase.LocalPlayer.SpawnRolesManager.OnSpawnRoleActivated -= OnSpawnRoleActivated;
        }

        private void PopWoDestroyed(object obj, WorldObjectDestroyedEventArgs args)
        {
            Pop();
        }

        private void Clone()
        {
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack handler, BaseEventData data) =>
            {
                handler.PopGroups(UIGroupFlags.GameObjectUI);
            });
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (ICloneHandler handler, BaseEventData data) =>
            {
                handler.Clone(MVGameControllerBase.WOCM.GetWorldObjectClient(woID), cloneToRoot: false, setAsPreviewItem: false);
            });
        }

        private void CloneRoot()
        {
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack handler, BaseEventData data) =>
            {
                handler.PopGroups(UIGroupFlags.GameObjectUI);
            });
            MVWorldObjectClient root = MVGameControllerBase.WOCM.GetWorldObjectClientRoot(woID);
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (ICloneHandler handler, BaseEventData data) =>
            {
                handler.Clone(root, cloneToRoot: false, setAsPreviewItem: false);
            });
        }

        private bool CanClone()
        {
            foreach (MVWorldObjectClient selectedWO in editorStateMachine.SelectedWOs)
            {
                if (!selectedWO.HasInteractionFlag(InteractionFlags.CanClone) || selectedWO.HasInteractionFlag(InteractionFlags.IsPreview))
                {
                    return false;
                }
            }
            return true;
        }

        private bool CanCloneRoot()
        {
            foreach (MVWorldObjectClient selectedWO in editorStateMachine.SelectedWOs)
            {
                if (!selectedWO.HasInteractionFlag(InteractionFlags.CanCloneRoot) || selectedWO.HasInteractionFlag(InteractionFlags.IsPreview))
                {
                    return false;
                }
            }
            return true;
        }

        public void RotateStepLeftX()
        {
            DoGizmoAction(GizmoAction.RotateStepX);
        }

        public void RotateStepRightX()
        {
            DoGizmoAction(GizmoAction.RotateStepXRight);
        }

        public void RotateStepLeftY()
        {
            DoGizmoAction(GizmoAction.RotateStepY);
        }

        public void RotateStepRightY()
        {
            DoGizmoAction(GizmoAction.RotateStepYRight);
        }

        public void RotateStepLeftZ()
        {
            DoGizmoAction(GizmoAction.RotateStepZ);
        }

        public void RotateStepRightZ()
        {
            DoGizmoAction(GizmoAction.RotateStepZRight);
        }

        public void FlipX()
        {
            DoGizmoAction(GizmoAction.FlipX);
        }

        public void FlipY()
        {
            DoGizmoAction(GizmoAction.FlipY);
        }

        public void FlipZ()
        {
            DoGizmoAction(GizmoAction.FlipZ);
        }

        private void DoGizmoAction(GizmoAction gizmoAction)
        {
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IGizmoHandler handler, BaseEventData data) =>
            {
                handler.IgnoreSelectionOnce();
            });
            if (objectLocked && !isSubscriber && subscriberActions.Contains(gizmoAction))
            {
                memberToRotate.Activate(TM._("XZ rotation is in early access for elite members"));
                return;
            }
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IGizmoHandler handler, BaseEventData data) =>
            {
                handler.Handle(gizmoAction);
            });
            UpdateRotationText();
        }

        public void ResetRotation()
        {
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IGizmoHandler handler, BaseEventData data) =>
            {
                handler.IgnoreSelectionOnce();
            });
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IGizmoHandler handler, BaseEventData data) =>
            {
                handler.Handle(GizmoAction.ResetRotation);
            });
            UpdateRotationText();
        }

        private void UpdateRotationText()
        {
            if (useRotationTexts)
            {
                Vector3 eulerAngles = worldObjectClient.Rotation.eulerAngles;
                xRotationText.text = Mathf.RoundToInt(eulerAngles.x).ToString() ?? "";
                yRotationText.text = Mathf.RoundToInt(eulerAngles.y).ToString() ?? "";
                zRotationText.text = Mathf.RoundToInt(eulerAngles.z).ToString() ?? "";
            }
        }
    }
}
