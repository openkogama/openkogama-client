using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    public static class CommonValues
    {
        public static int GameCoinBoostTime = 720000;

        public static float CompareThreshold => 0.7f;

        static CommonValues() { }
    }
}
