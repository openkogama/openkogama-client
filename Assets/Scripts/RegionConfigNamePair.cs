using System;
using UnityEngine;

[Serializable]
public class RegionConfigNamePair
{
    [SerializeField]
    private RegionConfigType regionType;
    [SerializeField]
    private RegionConfig regionConfig;

    public RegionConfigType RegionType => regionType;
    public RegionConfig RegionConfig => regionConfig;

    public enum RegionConfigType
    {
        none = 0,
        local = 1,
        dev = 2,
        test = 3,
        friends = 4,
        br = 5,
        www = 6,
        ut = 7
    }

    public RegionConfigNamePair() { }

    public static RegionConfigType RegionNameToType(string regionName)
    {
        switch (regionName)
        {
        case "local":
            return RegionConfigType.local;
        case "dev":
            return RegionConfigType.dev;
        case "test":
            return RegionConfigType.test;
        case "na":
            return RegionConfigType.friends;
        case "br":
            return RegionConfigType.br;
        case "eu":
            return RegionConfigType.www;
        case "ut":
            return RegionConfigType.ut;
        default:
            return RegionConfigType.none;
        }
    }
}
