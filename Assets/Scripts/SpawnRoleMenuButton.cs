using System;
using MV.Common;
using UnityEngine;
using UnityEngine.EventSystems;

public class SpawnRoleMenuButton : MonoBehaviour
{
    [SerializeField]
    private SpawnRoleMenu spawnRoleMenuPrefab;
    [SerializeField]
    private GameObject buttonObject;

    public SpawnRoleMenuButton() { }

    private void Start() { }
    private void OnDestroy() { }
    private void AvatarStateChanged(SpawnRoleModeType state) { }
    private void SetButtonIsActive() { }
    public void ShowSpawnRoleMenu() { }
}
