using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class SpawnRoleAvatarSelectionDataController : MonoBehaviour, IHandleSpawnRoleAvatarSelectionData
{
    private List<SpawnRoleAvatarSelectionData> avatarSelectionDataList;
    private UnityAction<List<SpawnRoleAvatarSelectionData>> onDataRecieved;

    public SpawnRoleAvatarSelectionDataController() { }

    public void TryGetSpawnRoleAvatarSelectionData(UnityAction<List<SpawnRoleAvatarSelectionData>> onDataReady) { }
    private void OnDestroy() { }
    private void GameOnReceivedAvatarBodiesFromQuery(object sender, ReceivedItemFromQueryEventArgs e) { }
}
