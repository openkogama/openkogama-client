using System;
using System.Collections.Generic;
using Localize;
using MV.Common;

public static class LocalizedEnums
{
    private static class MVConnStateLS
    {
        private static EnumLocalizeBookkeeping enumLocalizeBookkeeping;

        static MVConnStateLS() { }

        public static string Get(MVConnState enumVal) { return default; }
        private static void Init(Dictionary<int, string> map) { }
    }

    private static class MVJoinStateLS
    {
        private static EnumLocalizeBookkeeping enumLocalizeBookkeeping;

        static MVJoinStateLS() { }

        public static string Get(MVEventCodes enumVal) { return default; }
        private static void Init(Dictionary<int, string> map) { }
    }

    private static class XPRewardTypeLS
    {
        private static EnumLocalizeBookkeeping enumLocalizeBookkeeping;

        static XPRewardTypeLS() { }

        public static string Get(XPRewardType enumVal) { return default; }
        private static void Init(Dictionary<int, string> map) { }
    }

    private static class AccessoryCategoryLS
    {
        private static EnumLocalizeBookkeeping enumLocalizeBookkeeping;

        static AccessoryCategoryLS() { }

        public static string Get(AccessoryCategoryClient enumVal) { return default; }
        private static void Init(Dictionary<int, string> map) { }
    }

    public static string _(MVConnState enumVal) { return default; }
    public static string _(MVEventCodes enumVal) { return default; }
    public static string _(XPRewardType enumVal) { return default; }
    public static string _(AccessoryCategoryClient enumVal) { return default; }
}
