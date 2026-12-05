using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

public class AccessoryShopDataClient
{
    public Dictionary<int, AccessoryDataClient> accessoryDatas = new Dictionary<int, AccessoryDataClient>();
    public AccessoryBundleClient accessoryBundle = new AccessoryBundleClient();

    [Preserve]
    public AccessoryShopDataClient() { }
}
