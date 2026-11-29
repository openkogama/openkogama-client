using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.Common;
using UnityEngine;

namespace MV.WorldObject
{
    public struct InteractionData
    {
        private static Dictionary<InteractionPackageType, InteractionData> sharedStaticValues;
        private float damage;
        private Vector3 impulse;
        private InteractionPackageType interactionType;
        private PlayerKilledByType playerKilledByType;

        public float Damage { get => default; }
        public Vector3 Impulse { get => default; }
        public InteractionPackageType InteractionType { get => default; }
        public PlayerKilledByType PlayerKilledByType { get => default; }

        [Flags]
        private enum ByteFlags : byte
        {
            InteractionType = 1,
            Damage = 2,
            Impulse = 4,
            PlayerKilledByType = 8
        }

        public InteractionData(InteractionPackageType interactionType) : this() { }
        public InteractionData(InteractionPackageType interactionType, Vector3 impulse) : this() { }
        public InteractionData(InteractionPackageType interactionType, float damage, Vector3 impulse) : this() { }
        public InteractionData(InteractionPackageType interactionType, PlayerKilledByType playerKilledByType) : this() { }
        public InteractionData(InteractionPackageType interactionType, Vector3 impulse, PlayerKilledByType playerKilledByType) : this() { }
        public InteractionData(InteractionPackageType interactionType, float damage, Vector3 impulse, PlayerKilledByType playerKilledByType) : this() { }
        private InteractionData(InteractionPackageType interactionType, float damage, Vector3 impulse, PlayerKilledByType playerKilledByType, bool isShared) : this() { }
        public InteractionData(byte[] byteArray) : this() { }
        static InteractionData() { }

        private static InteractionData GetSharedData(InteractionPackageType interactionType) { return default; }
        private static void Validate(InteractionData sharedInteractionData, InteractionPackageType interactionType, float damage, Vector3 impulse, PlayerKilledByType playerKilledByType) { }
        private static bool ValidateVector3(Vector3 validateVector) { return default; }
        public byte[] ToByteArray() { return default; }
        public override string ToString() { return default; }
    }
}
