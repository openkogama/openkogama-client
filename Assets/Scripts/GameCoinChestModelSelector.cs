using System;
using UnityEngine;

public class GameCoinChestModelSelector : MonoBehaviour
{
    public Renderer closedMesh;
    public Renderer openMesh;

    public GameCoinChestModelSelector() { }

    private void Awake() { }
    public void Open() { }
    public void Close() { }
    public bool IsVisible() { return default; }
}
