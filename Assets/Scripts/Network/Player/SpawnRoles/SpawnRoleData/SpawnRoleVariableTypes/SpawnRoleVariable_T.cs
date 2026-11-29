using System;

namespace Assets.Scripts.Network.Player.SpawnRoles.SpawnRoleData.SpawnRoleVariableTypes
{
    public class SpawnRoleVariable<T>
    {
        protected readonly SubscribableVariable<T> subscribableVariable;

        public T Value { get => default; }

        public event SubDelegate OnChange;

        public delegate void SubDelegate(T value);

        protected SpawnRoleVariable(T value) { }

        public override bool Equals(object obj) { return default; }
        public override int GetHashCode() { return default; }
        private void SubscribableVariableOnOnChange(T value) { }
        public static implicit operator T(SpawnRoleVariable<T> s) { return default; }
        public bool Equals(SpawnRoleVariable<T> other) { return default; }
        public static bool operator ==(SpawnRoleVariable<T> a, SpawnRoleVariable<T> b) { return default; }
        public static bool operator !=(SpawnRoleVariable<T> a, SpawnRoleVariable<T> b) { return default; }
        public static bool operator !=(SpawnRoleVariable<T> a, T b) { return default; }
        public static bool operator ==(SpawnRoleVariable<T> a, T b) { return default; }
        public static bool operator !=(T b, SpawnRoleVariable<T> a) { return default; }
        public static bool operator ==(T b, SpawnRoleVariable<T> a) { return default; }
    }
}
