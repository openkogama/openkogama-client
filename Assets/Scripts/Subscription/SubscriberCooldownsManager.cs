using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Subscription
{
    public class SubscriberCooldownsManager : MonoBehaviour
    {
        private static readonly int nrOfCooldownTypes;
        private static readonly Dictionary<CooldownType, float> cooldownTimes;
        private readonly Cooldown[] cooldowns;

        private struct Cooldown
        {
            public float LastUseTime;
        }

        public SubscriberCooldownsManager() { }
        static SubscriberCooldownsManager() { }

        private void Awake() { }
        public void Use(CooldownType type) { }
        public float CooldownTimeLeft(CooldownType type) { return default; }
        public bool IsInCooldown(CooldownType type) { return default; }
        public float CooldownFraction(CooldownType type) { return default; }
    }
}
