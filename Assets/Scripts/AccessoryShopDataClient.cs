using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

public class AccessoryShopDataClient
{
    public Dictionary<int, AccessoryDataClient> accessoryDatas;
    public AccessoryBundleClient accessoryBundle;

    [Preserve]
    public AccessoryShopDataClient() { }
}
