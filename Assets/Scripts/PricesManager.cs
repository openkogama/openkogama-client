using System;
using System.Collections.Generic;
using MV.Common;

public static class PricesManager
{
    private static Dictionary<object, object> prices;

    public static void Init(Dictionary<object, object> prices) { }
    public static void Reset() { }
    public static Price GetPrice(string priceName) { return default; }
}
