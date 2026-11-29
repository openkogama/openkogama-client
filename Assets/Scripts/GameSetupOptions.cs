using System;
using UnityEngine;

public class GameSetupOptions : MonoBehaviour
{
    [SerializeField]
    private ToggleButtonAnimation reviveToggleButton;
    private static bool isReviveEnabled;
    private static bool reviveUpdated;

    public static bool IsReviveEnabled { get => default; }

    public GameSetupOptions() { }
    static GameSetupOptions() { }

    private void Start() { }
    private void UpdateToggleInteractability() { }
    public void ToggleRevive() { }
}
