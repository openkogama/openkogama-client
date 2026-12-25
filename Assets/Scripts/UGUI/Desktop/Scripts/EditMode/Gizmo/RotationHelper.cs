using System;
using System.Collections.Generic;
using UnityEngine;

namespace UGUI.Desktop.Scripts.EditMode.Gizmo
{
    public class RotationHelper
    {
        private readonly EditorStateMachine editorStateMachine;

        public RotationHelper(EditorStateMachine editorStateMachine)
        {
            this.editorStateMachine = editorStateMachine;
        }

        public void ResetRotation()
        {
            if (IsRotationInvalid())
            {
                return;
            }
            List<WorldObjectClientRef> targets = new List<WorldObjectClientRef>();
            foreach (int selectedID in editorStateMachine.SelectedIDs)
            {
                targets.Add(MVGameControllerBase.WOCM.GetWorldObjectClientRef(selectedID));
            }
            if (!ValidateTargets(targets))
            {
                return;
            }
            foreach (WorldObjectClientRef target in targets)
            {
                MVWorldObjectClient worldObjectClient = target.WorldObjectClient;
                worldObjectClient.ResetRotation();
                worldObjectClient.SyncRot = worldObjectClient.WorldRotation;
            }
            DoGridSnapping(targets);
            editorStateMachine.NetworkSelector.RequestReleaseOwnership(editorStateMachine.SelectedIDs);
        }

        public void RotateStep(RotationMode rotationMode, float rotationSpeed)
        {
            ScriptHooks.Real("editor.rotate_step", this, 2, ref rotationSpeed);
            if (IsRotationInvalid())
            {
                return;
            }
            List<WorldObjectClientRef> targets = new List<WorldObjectClientRef>();
            List<Transform> targetTransforms = new List<Transform>();
            foreach (int selectedID in editorStateMachine.SelectedIDs)
            {
                WorldObjectClientRef worldObjectClientRef = MVGameControllerBase.WOCM.GetWorldObjectClientRef(selectedID);
                targets.Add(worldObjectClientRef);
                targetTransforms.Add(worldObjectClientRef.WorldObjectClient.Transform);
            }
            Vector3 pivot = GetPivot(targets, targetTransforms);
            if (!ValidateTargets(targets))
            {
                return;
            }
            MVWorldObjectClient worldObjectClient = targets[0].WorldObjectClient;
            if (targets.Count == 1)
            {
                worldObjectClient.WorldEulerAngles = MathFunctions.RoundVector(worldObjectClient.WorldEulerAngles, 0);
                if ((worldObjectClient.HasInteractionFlag(InteractionFlags.CanRotateX) && rotationMode == RotationMode.X)
                    || (worldObjectClient.HasInteractionFlag(InteractionFlags.CanRotateY) && rotationMode == RotationMode.Y)
                    || (worldObjectClient.HasInteractionFlag(InteractionFlags.CanRotateZ) && rotationMode == RotationMode.Z))
                {
                    worldObjectClient.RotateAroundLocal(pivot, rotationMode, -rotationSpeed);
                    worldObjectClient.SyncRot = worldObjectClient.WorldRotation;
                }
            }
            else
            {
                foreach (WorldObjectClientRef target in targets)
                {
                    MVWorldObjectClient targetObject = target.WorldObjectClient;
                    targetObject.RotateAround(pivot, Vector3.up, -rotationSpeed);
                    targetObject.SyncRot = targetObject.WorldRotation;
                }
            }
            DoGridSnapping(targets);
            editorStateMachine.NetworkSelector.RequestReleaseOwnership(editorStateMachine.SelectedIDs);
        }

        private bool IsRotationInvalid()
        {
            return !editorStateMachine.NetworkSelector.RequestOwnership(editorStateMachine.SelectedIDs);
        }

        private static Vector3 GetPivot(List<WorldObjectClientRef> targets, List<Transform> targetTransforms)
        {
            if (targets.Count == 1)
            {
                return targets[0].WorldObjectClient.WorldPivot;
            }
            return SharedCubeFunctions.GetWorldCenter(targetTransforms);
        }

        public static void DoGridSnapping(List<WorldObjectClientRef> targets)
        {
            float gridSize = ((!MVGameControllerBase.EditModeUI.IsGridSnap()) ? SharedCubeFunctions.NoneGridSize : SharedCubeFunctions.Gridsize);
            foreach (WorldObjectClientRef target in targets)
            {
                MVWorldObjectClient worldObjectClient = target.WorldObjectClient;
                if (worldObjectClient != null)
                {
                    worldObjectClient.SyncPos = worldObjectClient.GetClosestGridPoint(gridSize, worldObjectClient.WorldPosition);
                }
            }
        }

        public static bool ValidateTargets(List<WorldObjectClientRef> targets)
        {
            foreach (WorldObjectClientRef target in targets)
            {
                if (target.WorldObjectClient == null)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
