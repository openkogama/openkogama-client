using System;
using System.Collections.Generic;

public class BoostController
{
    public Action BoostCountChanged;
    private static readonly Dictionary<BoostType, Boost> boosts;
    private Dictionary<BoostType, Action> onBoostTypeUpdate;
    public List<BoostType> boostPriorityList;
    private Dictionary<BoostType, Boost> activeBoosts;
    private List<Boost> removeList;

    public BoostController() { }
    static BoostController() { }

    public void ActivateBoost(BoostType type) { }
    public void RemoveAllBoosts() { }
    private void BoostUpdated(BoostType type) { }
    public void AllowBoost(BoostType boost, bool allowed) { }
    public bool HasAvailableBoosts() { return default; }
    public void SubscribeToBoostChanged(BoostType type, Action callback) { }
    public void UnSubscribeToBoostChanged(BoostType type, Action callback) { }
    public bool IsBoostActive(BoostType type) { return default; }
    public Dictionary<BoostType, Boost> GetAllBoosts() { return default; }
    public Dictionary<BoostType, Boost> GetActiveBoosts() { return default; }
    public bool TryGetActiveBoost(BoostType type, out Boost boost) { boost = default; return default; }
    public bool TryGetBoost(BoostType type, out Boost boost) { boost = default; return default; }
}
