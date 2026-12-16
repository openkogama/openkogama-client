using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Subscription
{
    public class SubscriberCooldownsManager : MonoBehaviour
    {
        private static readonly int nrOfCooldownTypes = Enum.GetNames(typeof(CooldownType)).Length;

        private static readonly Dictionary<CooldownType, float> cooldownTimes = new Dictionary<CooldownType, float>
        {
            { CooldownType.Booster, 15f },
            { CooldownType.ContinueBoost, 45f },
            { CooldownType.PreviewTier, 150f },
            { CooldownType.ContinuePreviewTier, 150f },
            { CooldownType.GoldReward, 0f },
            { CooldownType.Revive, 30f },
            { CooldownType.SpawnRoleFreeTry, 150f },
            { CooldownType.FreeXP, 180f }
        };

        private readonly Cooldown[] cooldowns = new Cooldown[nrOfCooldownTypes];

        private struct Cooldown
        {
            public float LastUseTime;
        }

        public SubscriberCooldownsManager() { }
        static SubscriberCooldownsManager() { }

        private void Awake()
        {
            for (int i = 0; i < nrOfCooldownTypes; i++)
            {
                cooldowns[i].LastUseTime = -9999f;
            }
        }

        public void Use(CooldownType type)
        {
            cooldowns[(int)type].LastUseTime = Time.time;
        }

        public float CooldownTimeLeft(CooldownType type)
        {
            return cooldownTimes[type] - (Time.time - cooldowns[(int)type].LastUseTime);
        }

        public bool IsInCooldown(CooldownType type)
        {
            return CooldownTimeLeft(type) > 0f;
        }

        public float CooldownFraction(CooldownType type)
        {
            return Mathf.Clamp01((Time.time - cooldowns[(int)type].LastUseTime) / cooldownTimes[type]);
        }
    }
}
