using System;
using Assets.Scripts.Network.Player.SpawnRoles.SpawnRoleData.SpawnRoleVariableTypes;
using MV.Common;

public class SpawnRoleModeTypeWrapper
{
    private readonly SpawnRoleVariable<SpawnRoleModeType> spawnRoleType;

    public event Action<SpawnRoleModeType> OnChange;

    public SpawnRoleModeTypeWrapper(SpawnRoleVariable<SpawnRoleModeType> spawnRoleType) { }

    public bool IsInMode(SpawnRoleModeType t) { return default; }
    private void OnChangeInternal(SpawnRoleModeType obj) { }
}
