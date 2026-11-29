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
        public static readonly Dictionary<object, object> DefaultData;
        private static readonly Dictionary<object, object> minValues;
        private static readonly Dictionary<object, object> maxValues;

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

        static MvTextMsgData() { }

        public static float MinValue(string key) { return default; }
        public static float MaxValue(string key) { return default; }
        public static Dictionary<object, object> MigrateDataBasedOnVersion(Dictionary<object, object> data) { return default; }
        public static List<string> GetMigratedDataKeysBasedOnVersion(int version) { return default; }
    }
}
