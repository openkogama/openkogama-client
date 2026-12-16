using System;
using System.Collections.Generic;
using System.Linq;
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
            if (regionConfigType == RegionConfigNamePair.RegionConfigType.none)
            {
                regionConfigType = DetectRegionFromEnvironment();
                Debug.Log("RegionConfigManager.GetRegionConfig::Detect region: " + regionConfigType);
            }
            RegionConfigNamePair regionConfigNamePair = expectedRegionValues.FirstOrDefault(x => x.RegionType == regionConfigType);
            if (regionConfigNamePair == null)
            {
                throw new Exception($"RegionConfig not found for region \"{regionConfigType}\" in expected region values: {expectedRegionValues.BuildStringRecursive()}");
            }
            return regionConfigNamePair.RegionConfig;
        }
    }

    public RegionConfigManager() { }

    private RegionConfigNamePair.RegionConfigType DetectRegionFromEnvironment()
    {
        if (MVGameControllerBase.GameSessionData == null)
        {
            Debug.LogError("RegionConfigManager::DetectRegionFromEnvironment() - GameSessionData is null!");
        }
        else
        {
            RegionConfigNamePair.RegionConfigType sessionRegion = RegionConfigNamePair.RegionNameToType(MVGameControllerBase.GameSessionData.region);
            if (expectedRegionValues.Any(x => x.RegionType == sessionRegion))
            {
                Debug.Log($"Region {sessionRegion} extracted from from session data: {MVGameControllerBase.GameSessionData.region}");
                return sessionRegion;
            }
        }
        string[] commandLineArgs = Environment.GetCommandLineArgs();
        for (int i = 0; i < commandLineArgs.Length; i++)
        {
            if (commandLineArgs[i] == "--region" || commandLineArgs[i] == "-region")
            {
                if (i + 1 >= commandLineArgs.Length)
                {
                    return RegionConfigNamePair.RegionConfigType.local;
                }
                return RegionConfigNamePair.RegionNameToType(commandLineArgs[i + 1]);
            }
        }
        Debug.Log("region: " + RegionConfigNamePair.RegionConfigType.local);
        return RegionConfigNamePair.RegionConfigType.local;
    }
}
