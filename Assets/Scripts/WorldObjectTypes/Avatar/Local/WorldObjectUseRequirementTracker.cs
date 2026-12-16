using System;
using System.Collections.Generic;
using Assets.Scripts.AdIntegration;
using UnityEngine;
using UnityEngine.Events;

namespace WorldObjectTypes.Avatar.Local
{
    public class WorldObjectUseRequirementTracker : Dictionary<int, float>
    {
        private UnityAction<bool> onAdFinishedCallback;
        private readonly Dictionary<UseRequirementType, float> timeouts = new Dictionary<UseRequirementType, float> { { UseRequirementType.RewardedAd, 15f } };

        public WorldObjectUseRequirementTracker() { }

        public bool HasUnlocked(int worldObjectID)
        {
            return TryGetValue(worldObjectID, out var value) && Time.time < value;
        }

        public void PayUse(UseRequirementType requirementType, int worldObjectID, UnityAction<bool> onAdFinished)
        {
            if (MVGameControllerBase.EditModeUI != null)
            {
                onAdFinished?.Invoke(true);
                return;
            }
            if (!MVGameControllerBase.AdManager.ReadyForRewardedAdRequest)
            {
                onAdFinished?.Invoke(false);
                return;
            }
            if (onAdFinishedCallback != null)
            {
                Debug.LogError("An ad is already on-going");
            }
            onAdFinishedCallback = onAdFinished;
            MVGameControllerBase.AdManager.RequestRewardedAd(RewardedAdCallback, AdContext.UseRequirement);
        }

        public void UseRequirementFulfilled(UseRequirementType requirementType, int worldObjectID)
        {
            this[worldObjectID] = timeouts[requirementType] + Time.time;
        }

        private void RewardedAdCallback(RewardedAdResult obj)
        {
            onAdFinishedCallback?.Invoke(obj == RewardedAdResult.RewardUnlocked);
            onAdFinishedCallback = null;
        }
    }
}
