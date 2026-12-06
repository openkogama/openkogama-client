using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class RegionConfigManager : ScriptableObject
{
    private RegionConfigNamePair.RegionConfigType regionConfigType;
    [SerializeField]
    private List<RegionConfigNamePair> expectedRegionValues;

    public RegionConfig RegionConfig
    {
        get
        {
            if (RegionTag == "local")
            {
                return local;
            }
            if (RegionTag == "dev")
            {
                return dev;
            }
            if (RegionTag == "test")
            {
                return test;
            }
            if (RegionTag == "friends")
            {
                return friends;
            }
            if (RegionTag == "br")
            {
                return br;
            }
            if (RegionTag == "www")
            {
                return www;
            }
            throw new Exception("RegionConfig not found");
        }
    }

    public RegionConfigManager() { }

    private RegionConfigNamePair.RegionConfigType DetectRegionFromEnvironment() { return default; }
}
