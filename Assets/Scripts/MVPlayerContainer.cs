using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using MV.WorldObject;

public class MVPlayerContainer : IEnumerator, IEnumerable<KeyValuePair<int, MVPlayer>>
{
    private readonly Dictionary<int, MVPlayer> players;
    private readonly Dictionary<int, MVPlayer> pendingPlayers;
    private int localPlayerActorNumber;
    public Action OnPlayerListChanged;
    public Action OnPlayerListLoaded;
    public Action OnLocalPlayerReady;
    public Action OnLocalPlayerTeamChanged;

    public MVLocalPlayer LocalPlayer { get => default; }
    public int Count { get => default; }
    public int PendingPlayersCount { get => default; }
    public Dictionary<int, MVPlayer> Values { get => default; }
    public Dictionary<int, MVPlayer> ActivePlayers { get => default; }
    public MVPlayer this[int actorNumber] { get => default; }
    public object Current { get => default; }

    public MVPlayerContainer() { }

    public void SetLocalPlayer(int actorNumber) { }
    public bool TryGetPlayerByProfileId(int profileId, out MVPlayer player) { player = default; return default; }
    public void Add(MVPlayer player) { }
    public void Add(List<MVPlayer> playerList) { }
    public void Remove(int actorNr) { }
    public void UpdateTeam(int actorNr, MVTeam team) { }
    public void UpdateTeamForPlayersOnRemovedTeam(MVTeam removedTeam, MVTeam defaultTeam) { }
    public MVPlayer GetPlayerUnsafe(int actorNr) { return default; }
    public void SetPlayerReady(int actorNr, bool observer) { }
    public bool TryGetForStateChange(int actorNr, out MVPlayer player) { player = default; return default; }
    public bool TryGetValue(int actorNr, out MVPlayer player) { player = default; return default; }
    public bool ContainsKey(int actorNr) { return default; }
    public IEnumerator<KeyValuePair<int, MVPlayer>> GetEnumerator() { return default; }
    IEnumerator IEnumerable.GetEnumerator() { return default; }
    public bool MoveNext() { return default; }
    public void Reset() { }
    public void SendPlayerListEvents() { }
    public bool IsPendingPlayer(int actorId) { return default; }
}
