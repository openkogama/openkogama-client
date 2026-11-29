using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.HighlightSystem.HighlightPayloads;

namespace MV.WorldObject.MetaData
{
    public class ProfileMetaData
    {
        protected readonly bool IsInitialized;
        public FirstTimeState FirstTimeState;
        public ProfileHighlightState ProfileHighlightState;
        public ProfileSettingsState ProfileSettingsState;
        protected SerializeFlag serializeFlags;

        [Flags]
        public enum SerializeFlag : byte
        {
            Nothing = 0,
            FirstTimeState = 1,
            TestData = 4,
            ProfileHighlightState = 8,
            ProfileSettingsState = 16,
            GoldRewardLevel = 32,
            PlayNewGamesForGoldData = 64,
            All = 127
        }

        public ProfileMetaData() { }
        protected ProfileMetaData(bool isInitialized) { }

        public bool ShouldSerializeFirstTimeState() { return default; }
        public bool ShouldSerializeTestData() { return default; }
        public bool ShouldSerializeProfileHighlightState() { return default; }
        public bool ShouldSerializeProfileSettingsState() { return default; }
    }
}
