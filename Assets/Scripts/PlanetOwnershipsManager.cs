using System;
using System.Collections.Generic;
using MV.WorldObject.OwnershipData;
using UnityEngine;

public class PlanetOwnershipsManager : MonoBehaviour
{
    public static PlanetOwnershipsManager Instance { get; private set; }
    public Dictionary<int, PlanetOwnershipsEntry> PlanetOwnershipsEntries { get; private set; }
    public Dictionary<int, List<int>> PlanetPermissionsEntries { get; private set; }
    public bool RecievedPlanetOwnershipData { get; private set; }
    public bool ReceivedPlanetPermissionsData { get; private set; }

    public event Action<Dictionary<int, PlanetOwnershipsEntry>> OnReceivedPlanetOwnershipData;
    public event Action<Dictionary<int, List<int>>> OnReceivedPlanetPermissionsData;

    public PlanetOwnershipsManager() { }

    private void Awake() { }
    public void RecievedPlanetOwnershipsDataCallback(PlanetOwnershipsData data) { }

    private void ReceivedPlanetPermissionsDataCallback(Dictionary<int, List<int>> data)
    {
        ReceivedPlanetPermissionsData = true;
        PlanetPermissionsEntries = data;
        this.OnReceivedPlanetPermissionsData?.Invoke(PlanetPermissionsEntries);
    }

    private void JSON_Unstripper() { }
    private void OnDestroy() { }
}
