using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;
using UnityEngine.EventSystems;

namespace WorldObjectInteractionSystem.UseSystem
{
    public class RewardedAdRequirement : UseRequirement
    {
        private const UseRequirementType RequirementType = UseRequirementType.RewardedAd;
        private readonly Vector3 displayObjectOffset;
        private int worldObjectID = -1;
        private GameObject displayGO;
        private RewardedAdDisplayObject displayObject;
        private readonly GameObject displayObjectRoot;
        private bool requiresRewardedAd;
        private bool currentlyInAd;
        private readonly RewardedCheckNoCost checkNoCost;
        private readonly bool hasCheckNoCost;

        public override bool IsInputBlocking => true;
        public override bool IsInputBlockingNow => currentlyInAd;
        public override GameObject GameObject => displayGO;

        public RewardedAdRequirement(GameObject root)
        {
            displayObjectRoot = root;
            MVGameControllerBase.SpawnRoleDataMediatorLocal.OnKilled += OnLocalPlayerKilled;
        }

        public RewardedAdRequirement(GameObject root, RewardedCheckNoCost action)
        {
            displayObjectRoot = root;
            checkNoCost = action;
            hasCheckNoCost = checkNoCost != null;
            MVGameControllerBase.SpawnRoleDataMediatorLocal.OnKilled += OnLocalPlayerKilled;
        }

        public RewardedAdRequirement(GameObject root, Vector3 displayOffset)
            : this(root)
        {
            displayObjectOffset += displayOffset;
        }

        public RewardedAdRequirement(GameObject root, RewardedCheckNoCost action, Vector3 displayOffset)
            : this(root, action)
        {
            displayObjectOffset += displayOffset;
        }

        ~RewardedAdRequirement()
        {
            MVGameControllerBase.SpawnRoleDataMediatorLocal.OnKilled -= OnLocalPlayerKilled;
        }


        public override UseGUIResult GetCanUseGUIResult()
        {
            if (!requiresRewardedAd)
            {
                return UseGUIResult.NoUseButton;
            }
            if (MVGameControllerBase.Game.LocalPlayer.WorldObjectUseRequirementTracker.HasUnlocked(worldObjectID))
            {
                return UseGUIResult.NoCost;
            }
            return UseGUIResult.CanAfford;
        }

        public override UseRequirementType GetRequirementType()
        {
            return UseRequirementType.RewardedAd;
        }

        public override int GetRequirementValue()
        {
            return requiresRewardedAd ? 1 : 0;
        }

        public override ShowUseOption GetShowOption()
        {
            if (!requiresRewardedAd)
            {
                return ShowUseOption.Normal;
            }
            if (MVGameControllerBase.Game.LocalPlayer.WorldObjectUseRequirementTracker.HasUnlocked(worldObjectID))
            {
                return ShowUseOption.Normal;
            }
            return ShowUseOption.RewardedAdPossible;
        }


        public override void OnDataUpdate(Dictionary<object, object> data, int ownerID)
        {
            worldObjectID = ownerID;
            if (data.ContainsKey("rewardedAd"))
            {
                requiresRewardedAd = (bool)data["rewardedAd"];
                if (displayObject == null)
                {
                    CreateDisplayObject();
                }
                if (!requiresRewardedAd)
                {
                    Dictionary<object, object> dictionary = new Dictionary<object, object>();
                    dictionary.Add("rewardedAd", false);
                    MVGameControllerBase.OperationRequests.RemoveWorldObjectDataPartial(ownerID, dictionary);
                    UnityEngine.Object.Destroy(displayObject.gameObject);
                }
            }
        }

        public override void SetScale(Vector3 scale)
        {
            displayObject.transform.localScale = scale * 0.5f;
        }

        private void CreateDisplayObject()
        {
            displayGO = UnityEngine.Object.Instantiate(PrefabPool.Instance.RewardedAdDisplayPrefab.gameObject, displayObjectRoot.transform, worldPositionStays: true);
            displayGO.transform.localPosition = displayObjectOffset;
            displayObject = displayGO.GetComponent<RewardedAdDisplayObject>();
        }

        public override void DestroyRequirement(Dictionary<object, object> data)
        {
            if (displayObject != null)
            {
                displayObject.Destroy();
                UnityEngine.Object.Destroy(displayGO);
            }
        }

        public override void PayUseCost()
        {
            if (requiresRewardedAd && !MVGameControllerBase.Game.LocalPlayer.WorldObjectUseRequirementTracker.HasUnlocked(worldObjectID) && (!hasCheckNoCost || !checkNoCost()))
            {
                currentlyInAd = true;
                MVGameControllerBase.Game.LocalPlayer.WorldObjectUseRequirementTracker.PayUse(RequirementType, worldObjectID, OnAdFinished);
            }
        }

        private void OnLocalPlayerKilled(int localPlayerActorNr, int dmgDealerActorNr, PlayerKilledByType damageType)
        {
            OnAdFinished(adWasSuccessful: false);
        }

        private void OnAdFinished(bool adWasSuccessful)
        {
            currentlyInAd = false;
            if (adWasSuccessful)
            {
                MVGameControllerBase.Game.LocalPlayer.WorldObjectUseRequirementTracker.UseRequirementFulfilled(RequirementType, worldObjectID);
                StatHatWrapper.Count("Ad.RewardRequest.UseRequirement", 1);
                return;
            }
            ExecuteEvents.ExecuteHierarchy(displayGO, null, delegate(IModalPopupCreator x, BaseEventData y)
            {
                x.Create(MVGameControllerBase.AdManager.RewardedAdNotAvailableText, TM._("No Ad Available"));
            });
        }

        public override bool IsActive()
        {
            return displayGO != null;
        }

        public override void CalculatePosAroundPivot(Vector3 pivot, float spacingAngle, float distanceFromPivot)
        {
            Vector3 vector = new Vector3(0f, 0f, distanceFromPivot) + pivot;
            vector = Quaternion.Euler(0f, spacingAngle, 0f) * (pivot - vector) + pivot;
            displayGO.transform.localPosition = vector;
            displayGO.transform.LookAt(pivot + displayObjectRoot.transform.position);
            displayObject.transform.position += displayObjectOffset;
        }
    }
}
