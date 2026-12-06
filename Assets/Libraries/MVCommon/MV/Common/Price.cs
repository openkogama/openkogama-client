using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    public struct Price
    {
        public int gold;

        public Price(int[] price)
        {
            gold = price[0];
        }
    }
}
