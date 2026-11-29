using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine.Events;

public static class AccessoryDataManager
{
    public static UnityAction readyCallback;
    private static bool accessoriesRequested;
    private static bool accessoriesReady;
    private static AccessoryShopDataClient accessoryShopData;

    public static int AccessoryBundleId { get => default; }
    public static AccessoryBundleClient AccessoryBundleClient { get => default; }

    public static void SetReady() { }
    public static void Reset() { }
    public static void SetAccessoryData(string accessoryData) { }
    public static void SetToOwns(int streamingAssetId) { }
    public static AccessoryDataClient GetAccessoryDataByStreamingAssetId(int id) { return default; }
    public static AccessoryDataClient GetAccessoryDataByMetaDataId(int id) { return default; }
    public static Dictionary<AccessoryCategory, List<AccessoryDataClient>> GetAccessoriesCategoryMap() { return default; }
    public static List<AccessoryDataClient> GetAccessoriesByCategoryId(AccessoryCategory category) { return default; }
}
