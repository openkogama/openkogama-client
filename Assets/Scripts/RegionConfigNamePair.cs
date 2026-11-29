using System;
using UnityEngine;

[Serializable]
public class RegionConfigNamePair
{
    [SerializeField]
    private RegionConfigType regionType;
    [SerializeField]
    private RegionConfig regionConfig;

    public RegionConfigType RegionType { get => default; }
    public RegionConfig RegionConfig { get => default; }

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

    public static RegionConfigType RegionNameToType(string regionName) { return default; }
}
