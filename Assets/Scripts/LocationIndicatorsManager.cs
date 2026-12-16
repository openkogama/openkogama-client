using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MV.Common;
using MV.WorldObject.OwnershipData;
using UnityEngine;
using Object = UnityEngine.Object;

public class LocationIndicatorsManager : MonoBehaviour
{
    private const float UpdateIntervalSeconds = 0.5f;
    [SerializeField]
    private LocationIndicator indicatorPrefab;
    private Dictionary<int, LocationIndicator> indicators;
    private IEnumerator updateCoroutine;

    public static LocationIndicatorsManager Instance { get; private set; }

    public LocationIndicatorsManager() { }

    private void Awake()
    {
        if (Instance != null)
        {
            Object.Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    private void Start()
    {
        base.transform.SetAsFirstSibling();
        indicators = new Dictionary<int, LocationIndicator>();
        if (!PlanetOwnershipsManager.Instance.ReceivedPlanetPermissionsData)
        {
            PlanetOwnershipsManager.Instance.OnReceivedPlanetPermissionsData += ReceivedPlanetPermissionsDataCallback;
        }
        else
        {
            SetIndicatorsPermissions();
        }
        updateCoroutine = UpdateCoroutine();
        StartCoroutine(updateCoroutine);
    }

    private void JSON_Unstripper()
    {
        new PlanetOwnershipsData();
        new PlanetOwnershipsEntry();
    }

    private void ReceivedPlanetPermissionsDataCallback(Dictionary<int, List<int>> data)
    {
        SetIndicatorsPermissions();
    }

    private void SetIndicatorsPermissions()
    {
        Dictionary<int, List<int>> planetPermissionsEntries = PlanetOwnershipsManager.Instance.PlanetPermissionsEntries;
        foreach (KeyValuePair<int, LocationIndicator> indicator in indicators)
        {
            if (planetPermissionsEntries.ContainsKey(indicator.Key))
            {
                List<PlanetPermissionType> permissions = planetPermissionsEntries[indicator.Key].Select((int i) => (PlanetPermissionType)i).ToList();
                indicator.Value.SetPermisisons(permissions);
            }
        }
    }

    private IEnumerator UpdateCoroutine()
    {
        while (true)
        {
            CreateOrDestroyIndicators();
            yield return new WaitForSecondsRealtime(UpdateIntervalSeconds);
        }
    }

    private void CreateOrDestroyIndicators()
    {
        IEnumerable<MVPlayer> activePlayers = MVGameControllerBase.Game.MVPlayerContainer.ActivePlayers;
        List<int> list = new List<int>(indicators.Keys);
        bool flag = false;
        foreach (MVPlayer item in activePlayers)
        {
            bool flag2 = CreateIndicatorIfNotDefined(item);
            flag |= flag2;
            if (!flag2)
            {
                list.Remove(item.ProfileID);
            }
        }
        foreach (int item2 in list)
        {
            Object.Destroy(indicators[item2].gameObject);
            indicators.Remove(item2);
        }
        if (flag && PlanetOwnershipsManager.Instance.RecievedPlanetOwnershipData)
        {
            SetIndicatorsPermissions();
        }
    }

    private bool CreateIndicatorIfNotDefined(MVPlayer player)
    {
        if (indicators.ContainsKey(player.ProfileID))
        {
            return false;
        }
        if (player.ProfileID == MVGameControllerBase.LocalPlayer.ProfileID)
        {
            return false;
        }
        LocationIndicator locationIndicator = Object.Instantiate(indicatorPrefab, base.transform);
        locationIndicator.Initialize(player);
        indicators.Add(player.ProfileID, locationIndicator);
        return true;
    }

    private void OnDestroy()
    {
        if (MVGameControllerBase.IsAlive && MVGameControllerBase.Game != null)
        {
            PlanetOwnershipsManager.Instance.OnReceivedPlanetPermissionsData -= ReceivedPlanetPermissionsDataCallback;
        }
        StopCoroutine(updateCoroutine);
        foreach (int key in indicators.Keys)
        {
            Object.Destroy(indicators[key].gameObject);
        }
    }
}
