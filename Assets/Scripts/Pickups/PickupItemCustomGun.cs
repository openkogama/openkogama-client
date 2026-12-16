using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.WorldObjectTypes.CustomGun;
using CodeStage.AntiCheat.ObscuredTypes;
using MV.Common;
using UnityEngine;

namespace Assets.Scripts.Pickups
{
    internal class PickupItemCustomGun : PickupItemEditable
    {
        private const float UnlimitedAmmoAmmount = 999f;
        private const float EffectTimeoutTime = 0.05f;
        [SerializeField]
        private CustomItemAudioPlayer chargeAudioPlayer;
        [SerializeField]
        private AnimationCurve chargeCurve;
        [SerializeField]
        private Transform staticMuzzlePoint;
        [SerializeField]
        private ParticleSystem chargeParticles;
        [SerializeField]
        private ParticleSystem smokeParticles;
        [SerializeField]
        private ParticleSystem flareParticles;
        private bool canDoFOVZoom;
        private TimeoutClock fireEffectTimeout;
        private TimeoutClock bulletEffectTimeout;
        private IEnumerator chargeRoutine;
        private ObscuredInt currentAmmo;
        private ObscuredInt firedInBurst;
        private ObscuredFloat currentCharge;
        private ObscuredFloat initialFOV;
        private ObscuredFloat initialMouseSensitivity;

        public override AvatarItemType Type => AvatarItemType.CustomGun;

        protected new CustomGunConfiguration Configuration
        {
            get
            {
                return (CustomGunConfiguration)base.Configuration;
            }
            set
            {
                base.Configuration = value;
            }
        }

        public override bool HasUnlimitedAmmo { get => default; }
        public override bool FirstPerson => !Configuration.thirdPersonCamera;
        public override float ChargeState { get => default; }
        public override int Quantity => currentAmmo;
        public override int MaxAmmo { get => default; }
        protected override string FireSoundEffectName { get => default; }
        protected override string HitSoundEffectName { get => default; }
        protected override string AttackAnimationName => "CustomGunRecoil";
        protected override bool IsAmmoDepleted { get => default; }
        public override Color CrossHairColor { get => default; }

        protected class CustomGunConfiguration : PickupItemEditable.EditableItemConfiguration
        {
            public float movementSpeedWhileHeld;
            public int fireMode;
            public Vector3 muzzlePosition;
            public Vector3 muzzleDirection;
            public bool muzzleFlareOnFire;
            public float muzzleFlareSize;
            public Color muzzleFlareColor;
            public bool thirdPersonCamera;
            public bool smokeOnFire;
            public float shotsPerBurst;
            public float burstCooldownBetweenShots;
            public float projectilesPerShot;
            public bool chargeEnabled;
            public float chargeTime;
            public int chargeSoundEffect;
            public float chargeSoundEffectVolume;
            public bool chargeParticlesEnabled;
            public float chargeParticlesSize;
            public Color chargeParticlesColor;
            public bool chargeZoomEnabled;
            public float chargeZoomAmmount;
            public float chargeZoomTime;
            public float projectileSpeed;
            public float projectileSize;
            public Color projectileColor;
            public Color projectileTrailColor;
            public bool sparksOnHit;
            public float sparksSize;
            public Color sparksColor;

            public CustomGunConfiguration() { }
        }

        public PickupItemCustomGun() { }

        protected override void InitializeAudioPlayers() { }
        public override void ResetAmmo() { }
        public override void TriggerBegin(int instigatorActorNr) { }
        public override void TriggerEnd() { }
        private void FireWithCharge(CustomGunData.FireMode fireMode) { }
        private void FireSemiAutomaticWithCharge() { }
        protected override EditableItemConfiguration GetDefaultConfiguration() { return default; }
        protected override void SetConfiguration(Dictionary<object, object> itemData) { }
        public override void OnEquip() { }
        public override void OnStateChanged(Dictionary<object, object> newState) { }
        protected override void OnPickupNewEditableItem() { }
        private IEnumerator FetchFOV() { return default; }
        private void SoundStateUpdate() { }
        private void MuzzleStateUpdate() { }
        private void MovementSpeedStateUpdate() { }
        protected override void OnFire(bool isLocal) { }
        private Vector3 HandleBulletGenerationOnFire(bool isLocal) { return default; }
        private void HandleRecoil(Vector3 direction) { }
        private void HandleFiringStateAndAmmoOnFire() { }
        private void HandleFireEffects(bool isLocal) { }
        protected void PlayFireSoundEffect(bool isLocal) { }
        protected override void OnHit(VoxelHit voxelHit, Ray lineOfFire) { }
        private void OnLocalHit(VoxelHit voxelHit, Ray lineOfFire) { }
        public override bool IsSameItemData(Dictionary<object, object> itemData) { return default; }
        protected override void InterruptFire() { }

        public override void OnLeaveVehicleWithWeapon()
        {
            InterruptFire();
            canDoFOVZoom = false;
        }

        public override void OnEnterVehicleWithWeapon()
        {
            canDoFOVZoom = true;
        }

        private IEnumerator ChargeRoutine(int instigatorActorNr) { return default; }
    }
}
