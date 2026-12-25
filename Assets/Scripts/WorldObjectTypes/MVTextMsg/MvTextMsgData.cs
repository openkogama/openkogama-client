using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Assets.Scripts.WorldObjectTypes.MVTextMsg
{
    public static class MvTextMsgData
    {
        public const int LatestVersion = 2;
        public const float FontSizeConversion = 10f;
        public const string FontShaderPath = "TextMeshPro/Mobile/Distance Field";
        public static readonly Dictionary<object, object> DefaultData = new Dictionary<object, object>
        {
            { "version", 2 },
            { "text", "test" },
            { "fontSelection", 0 },
            { "textSize", 0.2f },
            { "textThickness", 0f },
            { "textColor", new float[] { 1f, 1f, 1f, 1f } },
            { "textOutline", false },
            { "textOutlineThickness", 0.1f },
            { "textOutlineColor", new float[] { 0f, 0f, 0f, 1f } },
            { "textItalic", false },
            { "textUnderscored", false },
            { "background", false },
            { "backgroundWidth", 30f },
            { "backgroundColor", new float[] { 0f, 0f, 0f, 0.5f } },
            { "backgroundRadius", 10f },
            { "backgroundOutline", false },
            { "backgroundOutlineThickness", 2f },
            { "backgroundOutlineColor", new float[] { 1f, 1f, 1f, 0.5f } },
            { "billboard", false }
        };
        private static readonly Dictionary<object, object> minValues = new Dictionary<object, object>
        {
            { "textSize", 1f },
            { "textThickness", -1f },
            { "textOutlineThickness", 0.01f },
            { "backgroundWidth", 1f },
            { "backgroundRadius", 0f },
            { "backgroundOutlineThickness", 0.1f }
        };
        private static readonly Dictionary<object, object> maxValues = new Dictionary<object, object>
        {
            { "textSize", 200f },
            { "textThickness", 1f },
            { "textOutlineThickness", 0.25f },
            { "backgroundWidth", 150f },
            { "backgroundRadius", 100f },
            { "backgroundOutlineThickness", 20f }
        };

        public abstract class Keys
        {
            public const string VersionKey = "version";
            public const string TextKey = "text";
            public const string FontSelectionKey = "fontSelection";
            public const string TextSizeKey = "textSize";
            public const string TextThicknessKey = "textThickness";
            public const string TextColorKey = "textColor";
            public const string TextOutlineToggleKey = "textOutline";
            public const string TextOutlineThicknessKey = "textOutlineThickness";
            public const string TextOutlineColorKey = "textOutlineColor";
            public const string TextItalicToggleKey = "textItalic";
            public const string TextUnderscoredToggleKey = "textUnderscored";
            public const string BackgroundToggleKey = "background";
            public const string BackgroundWidthKey = "backgroundWidth";
            public const string BackgroundColorKey = "backgroundColor";
            public const string BackgroundRadiusKey = "backgroundRadius";
            public const string BackgroundOutlineToggleKey = "backgroundOutline";
            public const string BackgroundOutlineThicknessKey = "backgroundOutlineThickness";
            public const string BackgroundOutlineColorKey = "backgroundOutlineColor";
            public const string BillboardToggleKey = "billboard";

            protected Keys() { }
        }

        public static float MinValue(string key)
        {
            return minValues.GetValueOrDefault(key, 0f);
        }

        public static float MaxValue(string key)
        {
            return maxValues.GetValueOrDefault(key, float.PositiveInfinity);
        }

        public static Dictionary<object, object> MigrateDataBasedOnVersion(Dictionary<object, object> data)
        {
            int version = data.GetValueOrDefault(Keys.VersionKey, 1);
            if (version == 1)
            {
                string text = data.GetValueOrDefault(Keys.TextKey, (string)DefaultData[Keys.TextKey]);
                data[Keys.TextKey] = Regex.Replace(text, "<size=(\\d+)>", (Match match) =>
                {
                    float size = float.Parse(match.Groups[1].Value) / FontSizeConversion;
                    return string.Format("<size={0}>", size * (float)data.GetValueOrDefault(Keys.TextSizeKey, DefaultData[Keys.TextSizeKey]));
                });
            }
            return data;
        }

        public static List<string> GetMigratedDataKeysBasedOnVersion(int version)
        {
            if (version == LatestVersion)
            {
                return null;
            }
            List<string> list = new List<string>(new string[] { Keys.VersionKey });
            if (version == 1)
            {
                list.Add(Keys.TextKey);
            }
            return list;
        }
    }
}
