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

    public SpawnStateWrapper(int respawnInterval, int respawnCount, int takenTime, Action<SpawnState> stateChangeCallback)
    {
        this.stateChangeCallback = stateChangeCallback;
        this.respawnInterval = respawnInterval;
        this.respawnCount = respawnCount;
        this.takenTime = takenTime;
        UpdateController.AddUpdateObject(this, UpdatePriority.UPDATEBUCKET_STANDARD);
    }

    public void UpdateControllerUpdate()
    {
        if (WaitForTicks.Diff(takenTime) > respawnInterval)
        {
            SpawnState = ((respawnCount >= 0 && takenCounter >= respawnCount) ? SpawnState.Taken : SpawnState.Listening);
        }
        else
        {
            SpawnState = SpawnState.Taken;
        }
        if (prevSpawnState != SpawnState)
        {
            if (SpawnState == SpawnState.Taken)
            {
                takenCounter++;
            }
            stateChangeCallback(SpawnState);
        }
        prevSpawnState = SpawnState;
    }

    public void UpdateControllerFixedUpdate()
    {
        throw new NotImplementedException();
    }

    public void Destroy()
    {
        UpdateController.RemoveUpdateObject(this);
    }

    public void UpdateConfiguration(SpawnStateConfiguration spawnStateConfiguration)
    {
        respawnInterval = spawnStateConfiguration.respawnInterval;
        respawnCount = spawnStateConfiguration.respawnCount;
        takenCounter = 0;
    }
}
