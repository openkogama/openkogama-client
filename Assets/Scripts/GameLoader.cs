using System;
using UnityEngine;

public class GameLoader : MonoBehaviour
{
    private static bool applicationStartUp;

    public GameLoader() { }
    static GameLoader() { }

    public static void UnloadGame() { }
    protected void Awake() { }
    protected void Start() { }
    private void Cleanup() { }
    private void CloseGame() { }
}
