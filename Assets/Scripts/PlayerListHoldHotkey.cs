using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerListHoldHotkey : MonoBehaviour
{
    [SerializeField]
    private PlayerListsLayout playerListsPrefab;
    private bool isActive;
    private bool registeredHotkeys;

    public PlayerListHoldHotkey() { }

    private void Start() { }
    public void CreatePlayerList() { }
    public void DestroyPlayerList() { }
    private void OnDestroy() { }
    private void OnDisable() { }
}
