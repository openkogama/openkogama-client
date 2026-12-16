using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using MV.Common;
using MV.WorldObject;

public class MVPlayerContainer : IEnumerator, IEnumerable<KeyValuePair<int, MVPlayer>>
{
    private readonly Dictionary<int, MVPlayer> players = new Dictionary<int, MVPlayer>();
    private readonly Dictionary<int, MVPlayer> pendingPlayers = new Dictionary<int, MVPlayer>();
    private int localPlayerActorNumber = -1;
    public Action OnPlayerListChanged;
    public Action OnPlayerListLoaded;
    public Action OnLocalPlayerReady;
    public Action OnLocalPlayerTeamChanged;

    public MVLocalPlayer LocalPlayer => (MVLocalPlayer)GetPlayerUnsafe(localPlayerActorNumber);
    public int Count => players.Count;
    public int PendingPlayersCount => pendingPlayers.Count;
    public Dictionary<int, MVPlayer>.ValueCollection Values => players.Values;
    public Dictionary<int, MVPlayer>.ValueCollection ActivePlayers => players.Values.Where((MVPlayer mvPlayer) => mvPlayer.PlayerState != PlayerGameState.Observer).ToDictionary((MVPlayer mvPlayer) => mvPlayer.ActorNr).Values;
    public MVPlayer this[int actorNumber] => players[actorNumber];
    public object Current => players.GetEnumerator().Current;

    public MVPlayerContainer() { }

    public void SetLocalPlayer(int actorNumber)
    {
        localPlayerActorNumber = actorNumber;
    }

    public bool TryGetPlayerByProfileId(int profileId, out MVPlayer player)
    {
        foreach (MVPlayer value in players.Values)
        {
            if (value.ProfileID == profileId)
            {
                player = value;
                return true;
            }
        }
        player = null;
        return false;
    }

    public void Add(MVPlayer player)
    {
        if (player.IsReady)
        {
            players.Add(player.ActorNr, player);
        }
        else
        {
            pendingPlayers.Add(player.ActorNr, player);
        }
    }

    public void Add(List<MVPlayer> playerList)
    {
        bool flag = false;
        foreach (MVPlayer player in playerList)
        {
            if (player.IsReady)
            {
                flag = true;
            }
            Add(player);
        }
        if (flag)
        {
            SendPlayerListEvents();
        }
        if (OnPlayerListLoaded != null)
        {
            OnPlayerListLoaded();
        }
    }

    public void Remove(int actorNr)
    {
        if (players.ContainsKey(actorNr) && pendingPlayers.ContainsKey(actorNr))
        {
            throw new Exception("Player contained in both players and pending players");
        }
        if (!players.ContainsKey(actorNr) && !pendingPlayers.ContainsKey(actorNr))
        {
            throw new Exception("Player not contained in either players or pendingPlayers");
        }
        if (players.ContainsKey(actorNr))
        {
            players.Remove(actorNr);
            SendPlayerListEvents();
        }
        if (pendingPlayers.ContainsKey(actorNr))
        {
            pendingPlayers.Remove(actorNr);
        }
    }

    public void UpdateTeam(int actorNr, MVTeam team)
    {
        MVPlayer playerUnsafe = GetPlayerUnsafe(actorNr);
        playerUnsafe.Team = team;
        if (playerUnsafe.IsReady)
        {
            if (playerUnsafe == LocalPlayer && OnLocalPlayerTeamChanged != null)
            {
                OnLocalPlayerTeamChanged();
            }
            SendPlayerListEvents();
        }
    }

    public void UpdateTeamForPlayersOnRemovedTeam(MVTeam removedTeam, MVTeam defaultTeam)
    {
        foreach (KeyValuePair<int, MVPlayer> pendingPlayer in pendingPlayers)
        {
            if (pendingPlayer.Value.Team == removedTeam)
            {
                UpdateTeam(pendingPlayer.Value.ActorNr, defaultTeam);
            }
        }
        foreach (KeyValuePair<int, MVPlayer> player in players)
        {
            if (player.Value.Team == removedTeam)
            {
                UpdateTeam(player.Value.ActorNr, defaultTeam);
            }
        }
    }

    public MVPlayer GetPlayerUnsafe(int actorNr)
    {
        if (pendingPlayers.ContainsKey(actorNr))
        {
            return pendingPlayers[actorNr];
        }
        if (players.ContainsKey(actorNr))
        {
            return players[actorNr];
        }
        throw new Exception("Could not get player unsafe");
    }

    public void SetPlayerReady(int actorNr, bool observer)
    {
        if (!pendingPlayers.ContainsKey(actorNr) && players.ContainsKey(actorNr) && !observer)
        {
            throw new Exception("Player already added to players list.");
        }
        if (!pendingPlayers.ContainsKey(actorNr))
        {
            if (observer)
            {
                return;
            }
            throw new Exception("Pending player not found");
        }
        MVPlayer mVPlayer = pendingPlayers[actorNr];
        pendingPlayers.Remove(actorNr);
        players.Add(mVPlayer.ActorNr, mVPlayer);
        if (observer)
        {
            mVPlayer.PlayerState = PlayerGameState.Observer;
        }
        else
        {
            mVPlayer.SetReady();
        }
        SendPlayerListEvents();
        if (actorNr == localPlayerActorNumber && OnLocalPlayerReady != null)
        {
            OnLocalPlayerReady();
            OnLocalPlayerReady = null;
        }
    }

    public bool TryGetForStateChange(int actorNr, out MVPlayer player)
    {
        if (players.TryGetValue(actorNr, out player))
        {
            return true;
        }
        if (pendingPlayers.TryGetValue(actorNr, out MVPlayer value) && value.PlayerState == PlayerGameState.Observer)
        {
            player = value;
            return true;
        }
        return false;
    }

    public bool TryGetValue(int actorNr, out MVPlayer player)
    {
        return players.TryGetValue(actorNr, out player);
    }

    public bool ContainsKey(int actorNr)
    {
        return players.ContainsKey(actorNr);
    }

    public IEnumerator<KeyValuePair<int, MVPlayer>> GetEnumerator()
    {
        return players.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return players.GetEnumerator();
    }

    public bool MoveNext()
    {
        return players.GetEnumerator().MoveNext();
    }

    public void Reset()
    {
        ((IEnumerator)players.GetEnumerator()).Reset();
        players.GetEnumerator().MoveNext();
    }

    private void SendPlayerListEvents()
    {
        if (OnPlayerListChanged != null)
        {
            OnPlayerListChanged();
        }
    }

    public bool IsPendingPlayer(int actorId)
    {
        return pendingPlayers.ContainsKey(actorId);
    }
}
