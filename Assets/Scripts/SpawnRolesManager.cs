using System;
using MV.WorldObject.SpawnRoles;
using UnityEngine;

public class SpawnRolesManager
{
    private readonly SpawnRolesRuntimeData spawnRolesRuntimeData;
    private readonly ISpawnRoleChangeHandler spawnRoleChangeHandler;

    public int SpawnRoleId { get => default; }

    public event Action<int> OnSpawnRoleActivated;

    public SpawnRolesManager(ISpawnRoleChangeHandler spawnRoleChangeHandler, SpawnRolesRuntimeData spawnRolesRuntimeData) { }

    public void ActivateSpawnRole(int newSpawnRoleId, Vector3 position, Quaternion rotation) { }
    public void OnAvatarCreated(int id) { }
    public void AddSpawnRole(int id) { }
}
