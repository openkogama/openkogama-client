using System;
using System.Collections.Generic;
using UnityEngine;

public class BoostIconManager : MonoBehaviour
{
    [SerializeField]
    private List<BoosterIcon> boosterIconPrefabs;

    public BoostIconManager() { }

    public GameObject CreateBoosterIcon(BoostType type) { return default; }
}
