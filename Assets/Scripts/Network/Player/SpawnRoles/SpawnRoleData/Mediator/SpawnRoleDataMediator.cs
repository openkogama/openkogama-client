using System;
using Assets.Scripts.Network.Player.SpawnRoles.SpawnRoleData.SpawnRoleVariableTypes;
using MV.Common;
using UnityEngine;

namespace Assets.Scripts.Network.Player.SpawnRoles.SpawnRoleData.Mediator
{
    public class SpawnRoleDataMediator
    {
        protected SpawnRoleDataReceiverInternal spawnRoleDataReceiver;
        public readonly SpawnRoleModeTypeWrapper SpawnRoleModeTypeWrapper;
        protected readonly SpawnRoleVariableInternal<int> woId;
        protected readonly SpawnRoleVariableInternal<SpawnRoleModeType> spawnRoleMode;
        protected readonly SpawnRoleVariableInternal<bool> isSeated;
        protected readonly SpawnRoleVariableInternal<float> health;
        protected readonly SpawnRoleVariableInternal<int> maxHealth;
        protected readonly SpawnRoleVariableInternal<float> shield;
        protected readonly SpawnRoleVariableInternal<bool> isInGunMode;
        protected readonly SpawnRoleVariableInternal<bool> isInVehicle;
        protected readonly SpawnRoleVariableInternal<Vector3> position;
        protected readonly SpawnRoleVariableInternal<Quaternion> rotation;
        protected readonly SpawnRoleVariableInternal<Vector3> scale;
        protected readonly SpawnRoleVariableInternal<Vector3> defaultScale;
        protected readonly SpawnRoleVariableInternal<float> size;
        protected readonly SpawnRoleVariableInternal<LastRespawnType> lastRespawnType;
        protected readonly SpawnRoleVariableInternal<bool> pickupItemIsInHand;
        protected readonly SpawnRoleVariableInternal<ReviveState> reviveState;
        protected readonly SpawnRoleVariableInternal<GamePassTier> tierRequirement;

        public SpawnRoleVariable<int> WoId { get => default; }
        public SpawnRoleVariable<SpawnRoleModeType> SpawnRoleMode { get => default; }
        public SpawnRoleVariable<bool> IsSeated { get => default; }
        public SpawnRoleVariable<float> Health { get => default; }
        public SpawnRoleVariable<int> MaxHealth { get => default; }
        public SpawnRoleVariable<float> Shield { get => default; }
        public SpawnRoleVariable<bool> IsInGunMode { get => default; }
        public SpawnRoleVariable<bool> IsInVehicle { get => default; }
        public SpawnRoleVariable<Vector3> Position { get => default; }
        public SpawnRoleVariable<Quaternion> Rotation { get => default; }
        public SpawnRoleVariable<bool> PickupItemIsInHand { get => default; }
        public SpawnRoleVariable<Vector3> DefaultScale { get => default; }
        public SpawnRoleVariable<Vector3> Scale { get => default; }
        public SpawnRoleVariable<GamePassTier> TierRequirement { get => default; }
        public SpawnRoleVariable<float> Size { get => default; }
        public SpawnRoleVariable<ReviveState> ReviveState { get => default; }
        public SpawnRoleVariable<LastRespawnType> LastAvatarRespawnType { get => default; }

        public event Action<int, int, PlayerKilledByType> OnKilled;
        public event Action OnSuicide;

        protected class SpawnRoleDataReceiverInternal : SpawnRoleDataReceiver
        {
            public SpawnRoleDataReceiverInternal() { }

            public void DeActivate() { }
        }

        protected class SpawnRoleVariableInternal<T> : SpawnRoleVariable<T>
        {
            public SubscribableVariable<T> SubscribableVariable { get => default; }

            public SpawnRoleVariableInternal(T value) : base(default(T)) { }
        }

        public SpawnRoleDataMediator() { }

        public void ActivateSpawnRole(ISpawnRoleLocal currentSpawnRole, ISpawnRoleLocal prevSpawnRole, Vector3 newPosition, Quaternion newRotation) { }
        private void DeActivatePrevSpawnRoleDataReceiver(ISpawnRoleLocal prevSpawnRole) { }
        private void SetupNewSpawnRoleDataReceiver() { }
        protected void SpawnRoleDataReceiverOnOnKilled(int localPlayerActorNr, int dmgDealerActorNr, PlayerKilledByType damageType) { }
        protected void SpawnRoleDataReceiverOnOnSuicide() { }
    }
}
