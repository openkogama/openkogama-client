using System;

public class SpawnStateWrapper : IUpdatecontrollerSubscriberUpdate
{
    private SpawnState prevSpawnState;
    private int takenTime;
    private int respawnInterval;
    private int respawnCount;
    private int takenCounter;
    private readonly Action<SpawnState> stateChangeCallback;

    public SpawnState SpawnState { get; private set; }

    public int TakenTime
    {
        set
        {
            takenTime = value;
        }
    }

    public struct SpawnStateConfiguration
    {
        public int respawnInterval;
        public int respawnCount;
    }

    public SpawnStateWrapper(int respawnInterval, int respawnCount, int takenTime, Action<SpawnState> stateChangeCallback) { }

    public void UpdateControllerUpdate() { }

    public void UpdateControllerFixedUpdate()
    {
        throw new NotImplementedException();
    }

    public void Destroy()
    {
        UpdateController.RemoveUpdateObject(this);
    }

    public void UpdateConfiguration(SpawnStateConfiguration spawnStateConfiguration) { }
}
