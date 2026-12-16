using System;
using System.Collections.Generic;
using MV.Common;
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

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        RecievedPlanetOwnershipData = false;
        MVGameControllerBase.OnPostGameInit = (MVGameControllerBase.OnPostGameInitDelegate)Delegate.Combine(MVGameControllerBase.OnPostGameInit, (MVGameControllerBase.OnPostGameInitDelegate)(() =>
        {
            if (MVGameControllerBase.GameMode != MVGameMode.CharacterEditor)
            {
                MVGameControllerBase.Game.ReceivedPlanetOwnershipData += RecievedPlanetOwnershipsDataCallback;
                MVGameControllerBase.Game.ReceivedPlanetPermissionsData += ReceivedPlanetPermissionsDataCallback;
                MVGameControllerBase.OperationRequests.GetAllPlanetPermissions(MVGameControllerBase.LocalPlayer.ProfileID);
                MVGameControllerBase.OperationRequests.GetActorsPlanetOwnerships(MVGameControllerBase.LocalPlayer.ProfileID);
            }
        }));
    }

    public void RecievedPlanetOwnershipsDataCallback(PlanetOwnershipsData data)
    {
        RecievedPlanetOwnershipData = true;
        PlanetOwnershipsEntries = new Dictionary<int, PlanetOwnershipsEntry>(data.planetOwnerships.Count);
        foreach (PlanetOwnershipsEntry planetOwnership in data.planetOwnerships)
        {
            PlanetOwnershipsEntries.Add(planetOwnership.profileID, planetOwnership);
        }
        this.OnReceivedPlanetOwnershipData?.Invoke(PlanetOwnershipsEntries);
    }

    private void ReceivedPlanetPermissionsDataCallback(Dictionary<int, List<int>> data)
    {
        ReceivedPlanetPermissionsData = true;
        PlanetPermissionsEntries = data;
        this.OnReceivedPlanetPermissionsData?.Invoke(PlanetPermissionsEntries);
    }

    private void JSON_Unstripper()
    {
        new PlanetOwnershipsData();
        new PlanetOwnershipsEntry();
    }

    private void OnDestroy()
    {
        if (MVGameControllerBase.IsAlive && MVGameControllerBase.Game != null)
        {
            MVGameControllerBase.Game.ReceivedPlanetOwnershipData -= RecievedPlanetOwnershipsDataCallback;
            MVGameControllerBase.Game.ReceivedPlanetPermissionsData -= ReceivedPlanetPermissionsDataCallback;
        }
    }
}
