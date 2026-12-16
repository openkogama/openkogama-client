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
        private int worldObjectID;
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

        public RewardedAdRequirement(GameObject root) { }
        public RewardedAdRequirement(GameObject root, RewardedCheckNoCost action) { }
        public RewardedAdRequirement(GameObject root, Vector3 displayOffset) { }
        public RewardedAdRequirement(GameObject root, RewardedCheckNoCost action, Vector3 displayOffset) { }

        ~RewardedAdRequirement() { }
        public override UseGUIResult GetCanUseGUIResult() { return default; }

        public override UseRequirementType GetRequirementType()
        {
            return UseRequirementType.RewardedAd;
        }

        public override int GetRequirementValue()
        {
            return requiresRewardedAd ? 1 : 0;
        }

        public override ShowUseOption GetShowOption() { return default; }
        public override void OnDataUpdate(Dictionary<object, object> data, int ownerID) { }
        public override void SetScale(Vector3 scale) { }
        private void CreateDisplayObject() { }
        public override void DestroyRequirement(Dictionary<object, object> data) { }
        public override void PayUseCost() { }
        private void OnLocalPlayerKilled(int localPlayerActorNr, int dmgDealerActorNr, PlayerKilledByType damageType) { }
        private void OnAdFinished(bool adWasSuccessful) { }

        public override bool IsActive()
        {
            return displayGO != null;
        }

        public override void CalculatePosAroundPivot(Vector3 pivot, float spacingAngle, float distanceFromPivot) { }
    }
}
