using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class RegionConfigManager : ScriptableObject
{
    private RegionConfigNamePair.RegionConfigType regionConfigType;
    [SerializeField]
    private List<RegionConfigNamePair> expectedRegionValues;

    public RegionConfig RegionConfig { get => default; }

    public RegionConfigManager() { }

    private RegionConfigNamePair.RegionConfigType DetectRegionFromEnvironment() { return default; }
}
