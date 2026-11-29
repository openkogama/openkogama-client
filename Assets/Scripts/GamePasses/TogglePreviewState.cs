using System;
using MV.Common;

namespace Assets.Scripts.GamePasses
{
    public class TogglePreviewState
    {
        public readonly GamePassTier previewTier;
        private readonly GamePassTier currentTier;
        private bool freeTry;

        public bool FreeTryWithoutAdAvailable { get => default; set { } }
        public bool IsOn { get => default; }
        public bool CanToggle { get => default; }

        public TogglePreviewState(GamePassTier previewTier, GamePassTier currentTier, bool freeFirstTry) { }
    }
}
