using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.GamePassSystem
{
    public class PlayerTierState
    {
        public readonly TierLockState tierLockState;
        public readonly int remainingGamePointRequired;
        public readonly int remainingGoldPriceRequired;
        public readonly int goldPriceRequirementBase;
        public readonly int gamePointRequirementBase;

        public PlayerTierState(TierLockState tierLockState, int remainingGamePointRequired, int gamePointRequirementBase, int remainingGoldPriceRequired, int goldPriceRequirementBase) { }

        public override string ToString() { return default; }
    }
}
