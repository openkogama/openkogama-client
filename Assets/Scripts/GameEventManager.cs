using System;
using MV.Common;
using MV.WorldObject.MetaData;
using UnityEngine;

public class GameEventManager
{
    private GameEventSubscribableVariable<int> gameEventSubscribableVariable;
    public readonly AvatarCommandsPlayModeManager AvatarCommandsPlayMode;
    public readonly AvatarCommandsBuildModeManager AvatarCommandsBuildMode;
    public readonly GameStateManager GameState;

    public event Action<FirstTimeEvent> OnFirstTimeEvent;
    public event Action<int> OnXPRewarded;

    private class GameEventSubscribableVariable<T> : SubscribableVariableBase<T>
    {
        public T ValueSet { set { } }

        public GameEventSubscribableVariable(T value) : base(default(T)) { }
    }

    public class GameStateManager
    {
        public Action OnEnableLobbyState;
        public Action OnDisableLobbyState;
        private GameEventSubscribableVariable<MVGameStateType> gameStateType;

        public SubscribableVariableBase<MVGameStateType> GameStateType { get => default; }

        public GameStateManager() { }

        public void NotifyGameStateType(MVGameStateType gameState) { }
    }

    public class AvatarCommandsPlayModeManager
    {
        public event Action OnKillSelf;
        public event Action OnSetRespawnWhenPossible;
        public event Action OnReadyScreenShot;
        public event Action OnEnterPlaymode;
        public event Action OnSetToSpawnPoint;
        public event Action<WinningConditionType> OnWinningConditionIntermediateDebriefing;
        public event Action OnRemoveFromGame;
        public event Action OnRespawn;
        public event Action OnSetToDeadMode;
        public event Action<int> OnMoveBodyToSafeSpot;
        public event Action<int> OnSpawnAtSafeSpot;
        public event Action OnSpawnAsGhost;
        public event Action OnReviveTimeElapsed;

        public AvatarCommandsPlayModeManager() { }

        public void KillSelf() { }
        public void ReviveTimeElapsed() { }
        public void EnterPlayingState() { }
        public void SetToDeadMode() { }
        public void Respawn() { }
        public void SetToSpawnPoint() { }
        public void SpawnAsGhost() { }
        public void SetRespawnWhenPossible() { }
        public void MoveBodyToSafeSpot(int index) { }
        public void SpawnAtSafeSpot(int safeSpotIndex) { }
        public void SetIntermediateDebriefing(WinningConditionType winningConditionType) { }
        public void RemoveFromGame() { }
        public void ReadyScreenShot() { }
    }

    public class AvatarCommandsBuildModeManager
    {
        public readonly LaserCommandsManager LaserCommands;

        public event Action<EditorEvent, object> OnEnterBuildStateEvent;
        public event Action<EditorEvent, object> OnExitBuildStateEvent;
        public event Action<Vector3, Quaternion> OnSetSpawn;
        public event Action OnSetToEditMode;

        public class LaserCommandsManager
        {
            public event Action<bool> OnLaserActiveChanged;
            public event Action<byte> OnCubeMaterialChanged;
            public event Action<LaserPointerState> OnChangeState;
            public event Action<Vector3> OnUpdatePosition;
            public event Action<float> OnActivateLaserForDuration;

            public LaserCommandsManager() { }

            public void SetLaserActiveState(bool isActive) { }
            public void SetCurrentCubeMaterial(byte cubeMaterial) { }
            public void ChangeState(LaserPointerState newState) { }
            public void UpdatePosition(Vector3 to) { }
            public void ActivateLaserForDuration(float duration) { }
        }

        public AvatarCommandsBuildModeManager() { }

        public void SetSpawn(Vector3 position, Quaternion rotation) { }
        public void SetToEditMode() { }
        public void EnterBuildStateEvent(EditorEvent editorEvent, object eventData) { }
        public void ExitBuildStateEvent(EditorEvent editorEvent, object eventData) { }
    }

    public GameEventManager() { }

    public void NotifyFirstTimeEvent(FirstTimeEvent firstTimeEvent) { }
    public void NotifyXPDeltaAmount(int xp) { }
}
