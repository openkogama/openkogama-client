using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.Common;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes;
using MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.GameBoosterSettings.GameBoosterSettingTypes;

namespace MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.GameBoosterSettings.GameBoosterPrototypeSettings
{
    public static class GameBoosterPrototypeSettingsManager
    {
        public static KogamaSettingWrapperBase CreateGameBoosterSettingPrototypes()
        {
            KogamaSettingsCollectionBase result = new KogamaSettingsCollectionBase("GameBoosterPrototypeSetting", null);
            CreateDefaultInt(50, 10, 100, "PoisonResist", result);
            CreateDefaultInt(50, 10, 100, "JumpPower", result);
            CreateDefaultInt(10, 5, 100, "Speed", result);
            CreateDefaultInt(50, 25, 200, "Health", result);
            CreateDefaultBool("GameCoinBoost", result);
            CreateDefaultBool("Ammo", result);
            CreateDefaultBool("XRayVision", result);
            return result;
        }

        public static List<GameBoosterSettingWithGoldSetting> GetSettingsSettingsList(KogamaSettingWrapperBase root)
        {
            List<GameBoosterSettingWithGoldSetting> inv = new List<GameBoosterSettingWithGoldSetting>();
            KogamaSettingTools.Traverse(root, (KogamaSettingWrapperBase settingNode) =>
            {
                if (settingNode is GameBoosterSettingWithGoldSetting)
                {
                    inv.Add((GameBoosterSettingWithGoldSetting)settingNode);
                }
            });
            return inv;
        }

        public static GameBoosterSettingWithGoldSetting CreateDefaultBool(string key, KogamaSettingsCollectionBase root)
        {
            GameBoosterSettingWithGoldSetting gameBoosterSettingWithGoldSetting = CreateDefaultGameBoosterSettingWithGoldSetting(key, root);
            KogamaSettingBoolBase kogamaSetting = new KogamaSettingBoolBase("sk", value: true, gameBoosterSettingWithGoldSetting);
            gameBoosterSettingWithGoldSetting.AddChild(kogamaSetting);
            return gameBoosterSettingWithGoldSetting;
        }

        public static GameBoosterSettingWithGoldSetting CreateDefaultInt(int defaultVal, int minVal, int maxVal, string key, KogamaSettingsCollectionBase root)
        {
            GameBoosterSettingWithGoldSetting gameBoosterSettingWithGoldSetting = CreateDefaultGameBoosterSettingWithGoldSetting(key, root);
            KogamaSettingNumericBase<int> kogamaSetting = new KogamaSettingNumericBase<int>("sk", defaultVal, minVal, maxVal, gameBoosterSettingWithGoldSetting);
            gameBoosterSettingWithGoldSetting.AddChild(kogamaSetting);
            return gameBoosterSettingWithGoldSetting;
        }

        private static GameBoosterSettingWithGoldSetting CreateDefaultGameBoosterSettingWithGoldSetting(string key, KogamaSettingsCollectionBase root)
        {
            GameBoosterSettingWithGoldSetting gameBoosterSettingWithGoldSetting = new GameBoosterSettingWithGoldSetting(key, root);
            gameBoosterSettingWithGoldSetting.AddChild(CreateGoldSetting(gameBoosterSettingWithGoldSetting));
            gameBoosterSettingWithGoldSetting.AddChild(CreateTimeSetting(gameBoosterSettingWithGoldSetting));
            root.AddChild(gameBoosterSettingWithGoldSetting);
            return gameBoosterSettingWithGoldSetting;
        }

        private static KogamaSettingNumericBase<int> CreateGoldSetting(GameBoosterSettingWithGoldSetting gameBoosterSettingWithGoldSetting)
        {
            return new KogamaSettingNumericBase<int>("gsk", 10, 5, 50, gameBoosterSettingWithGoldSetting);
        }

        private static KogamaSettingNumericBase<int> CreateTimeSetting(GameBoosterSettingWithGoldSetting gameBoosterSettingWithGoldSetting)
        {
            return new KogamaSettingNumericBase<int>("tsk", 600, 600, 600, gameBoosterSettingWithGoldSetting);
        }
    }
}
