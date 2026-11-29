using System;
using System.Collections.Generic;
using MV.WorldObject;

public class MVTeamManager
{
    private readonly Dictionary<MVTeam, string> teamNamesDefault;
    private Dictionary<MVTeam, string> teamNames;
    public OnTeamsUpdatedDelegate OnTeamsUpdated;
    private Dictionary<MVTeam, HashSet<int>> teams;

    public int NumSpawnPoint { get => default; }

    public event EventHandler<TeamEventArgs> OnTeamAdded;
    public event EventHandler<TeamEventArgs> OnTeamRemoved;

    public delegate void OnTeamsUpdatedDelegate();

    public MVTeamManager() { }

    public List<TeamData> GetTeamDatas(GameStatCounterType gameStatCounterType) { return default; }
    public Dictionary<MVTeam, string> GetTeamNames() { return default; }
    public void UpdateTeamName(MVTeam team, string name) { }
    public void SetTeamNameToDefault(MVTeam team) { }
    public void OnAddSpawnPoint(int woId, MVTeam team) { }
    public void OnRemoveSpawnPoint(int id, MVTeam team) { }
    public List<MVWorldObjectClient> GetSpawnPointsForTeam(MVTeam team) { return default; }
    public List<MVWorldObjectClient> GetOnlySpawnPointsForTeam(MVTeam team) { return default; }
    public MVTeam GetDefaultTeam() { return default; }
    public bool IsTeamActive(MVTeam team) { return default; }
    public int GetScore(MVTeam team, GameStatCounterType gameStatCounterType) { return default; }
    public int TeamCount() { return default; }
    public List<MVTeam> GetTeamList() { return default; }
    public bool HasTeam(MVTeam team) { return default; }
    public bool TeamHasSpawnPoints(MVTeam team) { return default; }
    public bool TeamHasSpawnRoles(MVTeam team) { return default; }
    public List<MVPlayer> GetPlayersInTeam(MVTeam team) { return default; }
    public MVTeam GetTeamFromActorNr(int actorNumber) { return default; }
    public int GetNoOfPlayersInTeam(MVTeam team) { return default; }
    public int GetNoOfPlayersInTeamWithoutLocalPlayer(MVTeam team) { return default; }
    public override string ToString() { return default; }
}
