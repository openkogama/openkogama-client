using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.Common;
using MV.WorldObject.AntiCheat;

namespace MV.WorldObject.GamePassSystem.GamePassProgressionDataObject
{
    public class GamePassProgressionDataObjectSharedValidator
    {
        public XPTiersRewardsValidator XpTiersRewardsValidator;

        public class XPTiersRewardsValidator
        {
            public Dictionary<GamePassTier, XPTierRewardValidator> xpTierRewardsValidators;

            public class XPTierRewardValidator
            {
                public bool isRemovalAllowed;
                public RangeValidator<int> rangeValidator;

                public XPTierRewardValidator(bool isRemovalAllowed, RangeValidator<int> rangeValidator) { }

                public int Validate(int xpTierReward, bool fixIfInValid) { return default; }
                public override string ToString() { return default; }
            }

            public XPTiersRewardsValidator() { }
            public XPTiersRewardsValidator(Dictionary<GamePassTier, RangeValidator<int>> xpRangeValidators, Dictionary<GamePassTier, bool> xpRewardRemovalAllowed) { }

            public void Validate(Dictionary<GamePassTier, int> xpTierRewards, bool fixIfInValid) { }
            public override string ToString() { return default; }
        }

        public GamePassProgressionDataObjectSharedValidator() { }
        public GamePassProgressionDataObjectSharedValidator(XPTiersRewardsValidator xpTiersRewardsValidator) { }
        public GamePassProgressionDataObjectSharedValidator(Dictionary<GamePassTier, RangeValidator<int>> xpRangeValidators, Dictionary<GamePassTier, bool> xpRewardRemovalAllowed) { }

        public GamePassProgressionDataObjectShared Validate(GamePassProgressionDataObjectShared gamePassProgressionDataObjectShared, bool fixIfInValid) { return default; }
        public override string ToString() { return default; }
    }
}
