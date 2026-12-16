using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.HighlightSystem.HighlightPayloads;

namespace MV.WorldObject.MetaData
{
    public class ProfileMetaData
    {
        protected readonly bool IsInitialized = true;
        public FirstTimeState FirstTimeState = new FirstTimeState();
        public ProfileHighlightState ProfileHighlightState = new ProfileHighlightState();
        public ProfileSettingsState ProfileSettingsState = new ProfileSettingsState();
        protected SerializeFlag serializeFlags = SerializeFlag.All;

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

        public ProfileMetaData()
        {
        }

        protected ProfileMetaData(bool isInitialized)
        {
            IsInitialized = isInitialized;
        }

        public bool ShouldSerializeFirstTimeState()
        {
            if (!IsInitialized)
            {
                throw new Exception("Can't serialize meta data. Not initialized.");
            }
            return (serializeFlags & SerializeFlag.FirstTimeState) != 0;
        }

        public bool ShouldSerializeTestData()
        {
            if (!IsInitialized)
            {
                throw new Exception("Can't serialize meta data. Not initialized.");
            }
            return (serializeFlags & SerializeFlag.TestData) != 0;
        }

        public bool ShouldSerializeProfileHighlightState()
        {
            if (!IsInitialized)
            {
                throw new Exception("Can't serialize meta data. Not initialized.");
            }
            return (serializeFlags & SerializeFlag.ProfileHighlightState) != 0;
        }

        public bool ShouldSerializeProfileSettingsState()
        {
            if (!IsInitialized)
            {
                throw new Exception("Can't serialize meta data. Not initialized.");
            }
            return (serializeFlags & SerializeFlag.ProfileSettingsState) != 0;
        }
    }
}
