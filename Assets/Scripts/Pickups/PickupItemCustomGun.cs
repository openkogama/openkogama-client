using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.WorldObjectTypes.CustomGun;
using CodeStage.AntiCheat.ObscuredTypes;
using MV.Common;
using MV.WorldObject;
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
        private bool canDoFOVZoom = true;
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

        public override bool HasUnlimitedAmmo => base.HasUnlimitedAmmo || Configuration.maxAmmo >= UnlimitedAmmoAmmount;
        public override bool FirstPerson => !Configuration.thirdPersonCamera && !ScriptHooks.Flag("third_person");
        public override float ChargeState => currentCharge;
        public override int Quantity => currentAmmo;
        public override int MaxAmmo => CalculateMaxAmmo(Mathf.Max(0, (int)Configuration.maxAmmo));
        protected override string FireSoundEffectName => CustomGunData.fireSoundEffects[Configuration.fireSoundEffect];
        protected override string HitSoundEffectName => CustomGunData.hitSoundEffects[Configuration.hitSoundEffect];
        protected override string AttackAnimationName => "CustomGunRecoil";
        protected override bool IsAmmoDepleted => (int)currentAmmo <= 0 && !HasUnlimitedAmmo;

        public override Color CrossHairColor
        {
            get
            {
                if (!Configuration.chargeEnabled)
                {
                    return base.CrossHairColor;
                }
                if ((float)currentCharge >= 1f || isFiring)
                {
                    return crossHairCanFire;
                }
                if (IsOnCooldown)
                {
                    return Color.Lerp(Color.black, crossHairCannotFireLow, (Time.time - lastFireTime) / (float)fireInterval);
                }
                return Color.Lerp(crossHairCannotFireLow, crossHairCannotFireHigh, currentCharge);
            }
        }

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

        public PickupItemCustomGun()
        {
            initialFOV = 70f;
        }

        protected override void InitializeAudioPlayers()
        {
            fireAudioPlayer = Instantiate(fireAudioPlayer, transform);
            hitAudioPlayer = Instantiate(hitAudioPlayer, transform);
            chargeAudioPlayer = Instantiate(chargeAudioPlayer, transform);
            fireAudioPlayer.Initialize(CustomGunData.fireSoundEffects);
            chargeAudioPlayer.Initialize(CustomGunData.chargeSoundEffects);
            hitAudioPlayer.Initialize(CustomGunData.hitSoundEffects);
        }

        public override void ResetAmmo()
        {
            currentAmmo = MaxAmmo;
            currentCharge = 0f;
        }

        public override void TriggerBegin(int instigatorActorNr)
        {
            CustomGunData.FireMode fireMode = (CustomGunData.FireMode)Configuration.fireMode;
            if (fireMode == CustomGunData.FireMode.Burst && isFiring)
            {
                return;
            }
            if (Configuration.chargeEnabled)
            {
                if (chargeRoutine != null)
                {
                    Coroutines.Stop(chargeRoutine);
                }
                chargeRoutine = ChargeRoutine(instigatorActorNr);
                Coroutines.Start(chargeRoutine);
                return;
            }
            switch (fireMode)
            {
            case CustomGunData.FireMode.Semi:
                base.TriggerBegin(instigatorActorNr);
                break;
            case CustomGunData.FireMode.Auto:
            case CustomGunData.FireMode.Burst:
                isFiring = true;
                break;
            }
        }

        public override void TriggerEnd()
        {
            CustomGunData.FireMode fireMode = (CustomGunData.FireMode)Configuration.fireMode;
            if (Configuration.chargeEnabled)
            {
                FireWithCharge(fireMode);
                if (Configuration.chargeZoomEnabled && owner.IsLocal)
                {
                    MVGameControllerBase.MainCameraManager.MainCamera.fieldOfView = initialFOV;
                    MVInputWrapper.MouseSensitivityModifier = initialMouseSensitivity;
                }
            }
            switch (fireMode)
            {
            case CustomGunData.FireMode.Semi:
                base.TriggerEnd();
                break;
            case CustomGunData.FireMode.Auto:
                isFiring = false;
                if (fireAudioPlayer.IsClipLooped(Configuration.fireSoundEffect))
                {
                    fireAudioPlayer.Stop();
                }
                break;
            }
        }

        private void FireWithCharge(CustomGunData.FireMode fireMode)
        {
            if (chargeRoutine != null)
            {
                Coroutines.Stop(chargeRoutine);
                chargeRoutine = null;
            }
            if (fireMode == CustomGunData.FireMode.Semi && (float)currentCharge >= 1f)
            {
                FireSemiAutomaticWithCharge();
            }
            if (Configuration.chargeParticlesEnabled)
            {
                chargeParticles.Stop();
            }
            chargeAudioPlayer.Stop();
            currentCharge = 0f;
        }

        private void FireSemiAutomaticWithCharge()
        {
            lastFireTime = Time.time;
            OnFire(owner.IsLocal);
            if (IsAmmoDepleted)
            {
                owner.GetComponent<MVEquipable>().Unequip();
            }
        }

        protected override EditableItemConfiguration GetDefaultConfiguration()
        {
            return new CustomGunConfiguration
            {
                name = (string)CustomGunData.DefaultValue(CustomGunData.Keys.Name),
                maxAmmo = (float)CustomGunData.DefaultValue(CustomGunData.Keys.MaxAmmo),
                damage = (float)CustomGunData.DefaultValue(CustomGunData.Keys.Damage),
                impulseStrength = (float)CustomGunData.DefaultValue(CustomGunData.Keys.ImpulseStrength),
                recoilStrength = (float)CustomGunData.DefaultValue(CustomGunData.Keys.RecoilStrength),
                fireAnimationTime = (float)CustomGunData.DefaultValue(CustomGunData.Keys.AttackAnimationTime),
                attackCooldown = (float)CustomGunData.DefaultValue(CustomGunData.Keys.AttackCooldown),
                radius = (float)CustomGunData.DefaultValue(CustomGunData.Keys.Radius),
                fireSoundEffect = (int)CustomGunData.DefaultValue(CustomGunData.Keys.FireSoundEffect),
                fireSoundEffectVolume = (float)CustomGunData.DefaultValue(CustomGunData.Keys.FireSoundEffectVolume),
                hitSoundEffect = (int)CustomGunData.DefaultValue(CustomGunData.Keys.HitSoundEffect),
                hitSoundEffectVolume = (float)CustomGunData.DefaultValue(CustomGunData.Keys.HitSoundEffectVolume),
                movementSpeedWhileHeld = (float)CustomGunData.DefaultValue(CustomGunData.Keys.MovementSpeedWhileHeld),
                fireMode = (int)CustomGunData.DefaultValue(CustomGunData.Keys.FireMode),
                muzzlePosition = CustomGunData.DefaultVector3(CustomGunData.Keys.MuzzlePosition),
                muzzleDirection = CustomGunData.DefaultVector3(CustomGunData.Keys.MuzzleDirection),
                muzzleFlareOnFire = (bool)CustomGunData.DefaultValue(CustomGunData.Keys.MuzzleFlareOnFire),
                muzzleFlareSize = (float)CustomGunData.DefaultValue(CustomGunData.Keys.MuzzleFlareSize),
                muzzleFlareColor = CustomGunData.DefaultColor(CustomGunData.Keys.MuzzleFlareColor),
                thirdPersonCamera = (bool)CustomGunData.DefaultValue(CustomGunData.Keys.ThirdPersonCamera),
                smokeOnFire = (bool)CustomGunData.DefaultValue(CustomGunData.Keys.SmokeOnFire),
                shotsPerBurst = (float)CustomGunData.DefaultValue(CustomGunData.Keys.ShotsPerBurst),
                burstCooldownBetweenShots = (float)CustomGunData.DefaultValue(CustomGunData.Keys.BurstCooldownBetweenShots),
                projectilesPerShot = (float)CustomGunData.DefaultValue(CustomGunData.Keys.ProjectilesPerShot),
                chargeEnabled = (bool)CustomGunData.DefaultValue(CustomGunData.Keys.ChargeEnabled),
                chargeTime = (float)CustomGunData.DefaultValue(CustomGunData.Keys.ChargeTime),
                chargeSoundEffect = (int)CustomGunData.DefaultValue(CustomGunData.Keys.ChargeSoundEffect),
                chargeSoundEffectVolume = (float)CustomGunData.DefaultValue(CustomGunData.Keys.ChargeSoundEffectVolume),
                chargeParticlesEnabled = (bool)CustomGunData.DefaultValue(CustomGunData.Keys.ChargeParticlesEnabled),
                chargeParticlesSize = (float)CustomGunData.DefaultValue(CustomGunData.Keys.ChargeParticlesSize),
                chargeParticlesColor = CustomGunData.DefaultColor(CustomGunData.Keys.ChargeParticlesColor),
                chargeZoomEnabled = (bool)CustomGunData.DefaultValue(CustomGunData.Keys.ChargeZoomEnabled),
                chargeZoomAmmount = (float)CustomGunData.DefaultValue(CustomGunData.Keys.ChargeZoomAmmount),
                chargeZoomTime = (float)CustomGunData.DefaultValue(CustomGunData.Keys.ChargeZoomTime),
                range = (float)CustomGunData.DefaultValue(CustomGunData.Keys.Range),
                projectileSpeed = (float)CustomGunData.DefaultValue(CustomGunData.Keys.ProjectileSpeed),
                projectileSize = (float)CustomGunData.DefaultValue(CustomGunData.Keys.ProjectileSize),
                projectileColor = CustomGunData.DefaultColor(CustomGunData.Keys.ProjectileColor),
                projectileTrailColor = CustomGunData.DefaultColor(CustomGunData.Keys.ProjectileTrailColor),
                sparksOnHit = (bool)CustomGunData.DefaultValue(CustomGunData.Keys.SparksOnHit),
                sparksSize = (float)CustomGunData.DefaultValue(CustomGunData.Keys.SparksSize),
                sparksColor = CustomGunData.DefaultColor(CustomGunData.Keys.SparksColor)
            };
        }

        protected override void SetConfiguration(Dictionary<object, object> itemData)
        {
            Configuration.cubeModelId = itemData.GetValueOrDefault(CustomGunData.Keys.CubeModelId, Configuration.cubeModelId);
            Configuration.name = itemData.GetValueOrDefault(CustomGunData.Keys.Name, Configuration.name);
            Configuration.damage = itemData.GetValueOrDefault(CustomGunData.Keys.Damage, Configuration.damage);
            Configuration.maxAmmo = itemData.GetValueOrDefault(CustomGunData.Keys.MaxAmmo, Configuration.maxAmmo);
            Configuration.impulseStrength = itemData.GetValueOrDefault(CustomGunData.Keys.ImpulseStrength, Configuration.impulseStrength);
            Configuration.recoilStrength = itemData.GetValueOrDefault(CustomGunData.Keys.RecoilStrength, Configuration.recoilStrength);
            Configuration.fireAnimationTime = itemData.GetValueOrDefault(CustomGunData.Keys.AttackAnimationTime, Configuration.fireAnimationTime);
            Configuration.attackCooldown = itemData.GetValueOrDefault(CustomGunData.Keys.AttackCooldown, Configuration.attackCooldown);
            Configuration.radius = itemData.GetValueOrDefault(CustomGunData.Keys.Radius, Configuration.radius);
            Configuration.fireSoundEffect = itemData.GetValueOrDefault(CustomGunData.Keys.FireSoundEffect, Configuration.fireSoundEffect);
            Configuration.fireSoundEffectVolume = itemData.GetValueOrDefault(CustomGunData.Keys.FireSoundEffectVolume, Configuration.fireSoundEffectVolume);
            Configuration.hitSoundEffect = itemData.GetValueOrDefault(CustomGunData.Keys.HitSoundEffect, Configuration.hitSoundEffect);
            Configuration.hitSoundEffectVolume = itemData.GetValueOrDefault(CustomGunData.Keys.HitSoundEffectVolume, Configuration.hitSoundEffectVolume);
            Configuration.movementSpeedWhileHeld = itemData.GetValueOrDefault(CustomGunData.Keys.MovementSpeedWhileHeld, Configuration.movementSpeedWhileHeld);
            Configuration.fireMode = itemData.GetValueOrDefault(CustomGunData.Keys.FireMode, Configuration.fireMode);
            Configuration.muzzlePosition = itemData.GetVector3OrDefault(CustomGunData.Keys.MuzzlePosition, Configuration.muzzlePosition);
            Configuration.muzzleDirection = itemData.GetVector3OrDefault(CustomGunData.Keys.MuzzleDirection, Configuration.muzzleDirection);
            Configuration.muzzleFlareOnFire = itemData.GetValueOrDefault(CustomGunData.Keys.MuzzleFlareOnFire, Configuration.muzzleFlareOnFire);
            Configuration.muzzleFlareSize = itemData.GetValueOrDefault(CustomGunData.Keys.MuzzleFlareSize, Configuration.muzzleFlareSize);
            Configuration.muzzleFlareColor = itemData.GetColorOrDefault(CustomGunData.Keys.MuzzleFlareColor, Configuration.muzzleFlareColor);
            Configuration.thirdPersonCamera = itemData.GetValueOrDefault(CustomGunData.Keys.ThirdPersonCamera, Configuration.thirdPersonCamera);
            Configuration.smokeOnFire = itemData.GetValueOrDefault(CustomGunData.Keys.SmokeOnFire, Configuration.smokeOnFire);
            Configuration.shotsPerBurst = itemData.GetValueOrDefault(CustomGunData.Keys.ShotsPerBurst, Configuration.shotsPerBurst);
            Configuration.burstCooldownBetweenShots = itemData.GetValueOrDefault(CustomGunData.Keys.BurstCooldownBetweenShots, Configuration.burstCooldownBetweenShots);
            Configuration.projectilesPerShot = itemData.GetValueOrDefault(CustomGunData.Keys.ProjectilesPerShot, Configuration.projectilesPerShot);
            Configuration.chargeEnabled = itemData.GetValueOrDefault(CustomGunData.Keys.ChargeEnabled, Configuration.chargeEnabled);
            Configuration.chargeTime = itemData.GetValueOrDefault(CustomGunData.Keys.ChargeTime, Configuration.chargeTime);
            Configuration.chargeSoundEffect = itemData.GetValueOrDefault(CustomGunData.Keys.ChargeSoundEffect, Configuration.chargeSoundEffect);
            Configuration.chargeSoundEffectVolume = itemData.GetValueOrDefault(CustomGunData.Keys.ChargeSoundEffectVolume, Configuration.chargeSoundEffectVolume);
            Configuration.chargeParticlesEnabled = itemData.GetValueOrDefault(CustomGunData.Keys.ChargeParticlesEnabled, Configuration.chargeParticlesEnabled);
            Configuration.chargeParticlesSize = itemData.GetValueOrDefault(CustomGunData.Keys.ChargeParticlesSize, Configuration.chargeParticlesSize);
            Configuration.chargeParticlesColor = itemData.GetColorOrDefault(CustomGunData.Keys.ChargeParticlesColor, Configuration.chargeParticlesColor);
            Configuration.chargeZoomEnabled = itemData.GetValueOrDefault(CustomGunData.Keys.ChargeZoomEnabled, Configuration.chargeZoomEnabled);
            Configuration.chargeZoomAmmount = itemData.GetValueOrDefault(CustomGunData.Keys.ChargeZoomAmmount, Configuration.chargeZoomAmmount);
            Configuration.chargeZoomTime = itemData.GetValueOrDefault(CustomGunData.Keys.ChargeZoomTime, Configuration.chargeZoomTime);
            Configuration.range = itemData.GetValueOrDefault(CustomGunData.Keys.Range, Configuration.range);
            Configuration.projectileSpeed = itemData.GetValueOrDefault(CustomGunData.Keys.ProjectileSpeed, Configuration.projectileSpeed);
            Configuration.projectileSize = itemData.GetValueOrDefault(CustomGunData.Keys.ProjectileSize, Configuration.projectileSize);
            Configuration.projectileColor = itemData.GetColorOrDefault(CustomGunData.Keys.ProjectileColor, Configuration.projectileColor);
            Configuration.projectileTrailColor = itemData.GetColorOrDefault(CustomGunData.Keys.ProjectileTrailColor, Configuration.projectileTrailColor);
            Configuration.sparksOnHit = itemData.GetValueOrDefault(CustomGunData.Keys.SparksOnHit, Configuration.sparksOnHit);
            Configuration.sparksSize = itemData.GetValueOrDefault(CustomGunData.Keys.SparksSize, Configuration.sparksSize);
            Configuration.sparksColor = itemData.GetColorOrDefault(CustomGunData.Keys.SparksColor, Configuration.sparksColor);
        }

        public override void OnEquip()
        {
            base.OnEquip();
            initialMouseSensitivity = MVInputWrapper.MouseSensitivityModifier;
        }

        public override void OnStateChanged(Dictionary<object, object> newState)
        {
            base.OnStateChanged(newState);
            MovementSpeedStateUpdate();
        }

        protected override void OnPickupNewEditableItem()
        {
            fireInterval = Configuration.attackCooldown;
            fireEffectTimeout = new TimeoutClock(EffectTimeoutTime);
            bulletEffectTimeout = new TimeoutClock(EffectTimeoutTime);
            ResetAmmo();
            SoundStateUpdate();
            MuzzleStateUpdate();
            Coroutines.Start(FetchFOV());
        }

        private IEnumerator FetchFOV()
        {
            yield return new WaitForSecondsRealtime(0.1f);
            initialFOV = MVGameControllerBase.MainCameraManager.CurrentCamera.FieldOfView;
        }

        private void SoundStateUpdate()
        {
            fireAudioPlayer.SetVolume(Configuration.fireSoundEffectVolume);
            chargeAudioPlayer.SetVolume(Configuration.chargeSoundEffectVolume);
            hitAudioPlayer.SetVolume(Configuration.hitSoundEffectVolume);
        }

        private void MuzzleStateUpdate()
        {
            muzzlePoint.localPosition = Configuration.muzzlePosition;
            staticMuzzlePoint.position = muzzlePoint.position;
            ParticleSystem.MainModule main = chargeParticles.main;
            main.startColor = Configuration.chargeParticlesColor;
            ParticleSystem.MainModule main2 = flareParticles.main;
            main2.startColor = Configuration.muzzleFlareColor;
            if (owner.WorldObjectOwner is MVAvatarRemote || Configuration.thirdPersonCamera)
            {
                main2.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.3f);
            }
            chargeParticles.transform.localScale = Vector3.one * Configuration.chargeParticlesSize;
            flareParticles.transform.localScale = Vector3.one * Configuration.muzzleFlareSize;
        }

        private void MovementSpeedStateUpdate()
        {
            MVAvatarLocal mVAvatarLocal = owner.WorldObjectOwner as MVAvatarLocal;
            if (mVAvatarLocal != null && mVAvatarLocal.AvatarMotor.WalkSpeedBase != Configuration.movementSpeedWhileHeld)
            {
                mVAvatarLocal.AvatarMotor.WalkSpeedBase = Configuration.movementSpeedWhileHeld;
            }
        }

        protected override void OnFire(bool isLocal)
        {
            Vector3 direction = HandleBulletGenerationOnFire(isLocal);
            HandleRecoil(direction);
            HandleFiringStateAndAmmoOnFire();
            HandleFireEffects(isLocal);
        }

        private Vector3 HandleBulletGenerationOnFire(bool isLocal)
        {
            Quaternion quaternion = Quaternion.LookRotation(owner.LookDirection, Vector3.up) * Quaternion.Euler(Configuration.muzzleDirection);
            Vector3 vector = quaternion * Vector3.right;
            Vector3 vector2 = quaternion * Vector3.up;
            Vector3 zero = Vector3.zero;
            for (int i = 0; (float)i < Configuration.projectilesPerShot; i++)
            {
                float num = UnityEngine.Random.Range(-1f, 1f);
                float num2 = UnityEngine.Random.Range(-1f, 1f);
                Vector3 vector3 = quaternion * Vector3.forward + vector * (num * Configuration.radius) + vector2 * (num2 * Configuration.radius);
                zero += vector3;
                Bullet bullet = Bullet.CreateBullet(PoolEnums.CustomGunBullet, staticMuzzlePoint.position, staticMuzzlePoint.localPosition.z - weaponHandle.localPosition.z);
                bullet.SetBulletAndTrailSettings(Configuration.projectileColor, Configuration.projectileTrailColor, Configuration.projectileSpeed, Configuration.projectileSize);
                bullet.onHit = (Bullet.OnHitDelegate)Delegate.Combine(bullet.onHit, new Bullet.OnHitDelegate(OnHit));
                if (isLocal)
                {
                    bullet.onHitLocal = (Bullet.OnHitDelegate)Delegate.Combine(bullet.onHitLocal, new Bullet.OnHitDelegate(OnLocalHit));
                }
                Ray lineOfFire = new Ray(owner.LookOrigin, vector3);
                if (Configuration.thirdPersonCamera)
                {
                    lineOfFire.origin += vector3 * Vector3.Dot(weaponHandle.position - owner.LookOrigin, vector3);
                }
                bullet.Fire(owner.GetAbsolutProjectileSpeed(Configuration.projectileSpeed), Configuration.range, lineOfFire, owner.IgnoreWOIDs, Configuration.thirdPersonCamera);
            }
            return zero / Configuration.projectilesPerShot;
        }

        private void HandleRecoil(Vector3 direction)
        {
            MVRigidBody component = owner.GetComponent<MVRigidBody>();
            if (component != null && Configuration.recoilStrength > Mathf.Epsilon)
            {
                component.AddImpulse(-direction * Configuration.recoilStrength);
            }
        }

        private void HandleFiringStateAndAmmoOnFire()
        {
            switch ((CustomGunData.FireMode)Configuration.fireMode)
            {
            case CustomGunData.FireMode.Semi:
                --currentAmmo;
                isFiring = false;
                break;
            case CustomGunData.FireMode.Auto:
                --currentAmmo;
                break;
            case CustomGunData.FireMode.Burst:
                if ((int)firedInBurst == 0)
                {
                    --currentAmmo;
                }
                ++firedInBurst;
                isFiring = (int)Configuration.shotsPerBurst - (int)firedInBurst > 0;
                fireInterval = (isFiring ? Configuration.burstCooldownBetweenShots : Configuration.attackCooldown);
                if (!isFiring)
                {
                    firedInBurst = 0;
                }
                if (!isFiring && fireAudioPlayer.IsClipLooped(Configuration.fireSoundEffect))
                {
                    fireAudioPlayer.Stop();
                }
                break;
            }
        }

        private void HandleFireEffects(bool isLocal)
        {
            if (fireEffectTimeout.IsInTimeout())
            {
                return;
            }
            PlayAnimation();
            PlayFireSoundEffect(isLocal);
            if (Configuration.smokeOnFire)
            {
                smokeParticles.Play();
            }
            if (Configuration.muzzleFlareOnFire)
            {
                flareParticles.Play();
            }
        }

        protected void PlayFireSoundEffect(bool isLocal)
        {
            if (!fireAudioPlayer.IsClipLooped(Configuration.fireSoundEffect))
            {
                Vector3 position = ((!isLocal) ? default(Vector3) : (Camera.main.transform.position + Camera.main.transform.forward));
                fireAudioPlayer.PlayClip(Configuration.fireSoundEffect, useAudioManager: true, position);
                return;
            }
            CustomGunData.FireMode fireMode = (CustomGunData.FireMode)Configuration.fireMode;
            float num = ((fireMode == CustomGunData.FireMode.Burst) ? Configuration.burstCooldownBetweenShots : Configuration.attackCooldown);
            if (fireMode != CustomGunData.FireMode.Semi && !fireAudioPlayer.IsPlaying && num <= 0.1f && isFiring)
            {
                fireAudioPlayer.PlayClip(Configuration.fireSoundEffect);
            }
            else if (fireMode == CustomGunData.FireMode.Semi || num > 0.1f)
            {
                fireAudioPlayer.PlayClipFraction(Configuration.fireSoundEffect, 0.1f);
            }
        }

        protected override void OnHit(VoxelHit voxelHit, Ray lineOfFire)
        {
            if (bulletEffectTimeout.IsInTimeout())
            {
                return;
            }
            hitAudioPlayer.PlayClip(Configuration.hitSoundEffect, useAudioManager: true, voxelHit.point);
            int woIDHighestInHierarchyWithComponent = MVGameControllerBase.WOCM.GetWoIDHighestInHierarchyWithComponent<InteractionDataHandlerBase>(voxelHit.woId);
            IBulletImpactVisualizer bulletImpactVisualizer = MVGameControllerBase.WOCM.GetWorldObjectClient(woIDHighestInHierarchyWithComponent) as IBulletImpactVisualizer;
            if (bulletImpactVisualizer != null)
            {
                bulletImpactVisualizer.VisualizeBulletImpact(voxelHit, lineOfFire, owner.WorldObjectOwner.OwnerActorNr, Configuration.damage);
            }
            else if (Configuration.sparksOnHit)
            {
                OneShotPooledParticleSystem.Instantiate(PoolEnums.WhiteSparks, voxelHit.point, Quaternion.LookRotation(voxelHit.normal), Configuration.sparksSize, Configuration.sparksColor);
            }
        }

        private void OnLocalHit(VoxelHit voxelHit, Ray lineOfFire)
        {
            MVGameControllerBase.Game.World.RuntimeEventManager.SendRemoveOneFineGrainedCube(voxelHit, Configuration.damage);
            int woIDHighestInHierarchyWithComponent = MVGameControllerBase.WOCM.GetWoIDHighestInHierarchyWithComponent<InteractionDataHandlerBase>(voxelHit.woId);
            MVWorldObjectClient worldObjectClient = MVGameControllerBase.WOCM.GetWorldObjectClient(woIDHighestInHierarchyWithComponent);
            if (worldObjectClient != null)
            {
                InteractionDataHandlerBase interactionDataHandlerBase = worldObjectClient.InteractionDataHandlerBase;
                if (interactionDataHandlerBase != null && !MVGameControllerBase.Game.LocalPlayer.IsOnSameTeam(worldObjectClient))
                {
                    InteractionData interaction = new InteractionData(InteractionPackageType.CustomGunHit, Configuration.damage, lineOfFire.direction * Configuration.impulseStrength, PlayerKilledByType.CustomGun);
                    interactionDataHandlerBase.HandleInteraction(owner, interaction, interactionIsLocal: false);
                }
            }
        }

        public override bool IsSameItemData(Dictionary<object, object> itemData)
        {
            return Configuration.name == itemData.GetValueOrDefault(CustomGunData.Keys.Name, "_ERROR_")
                && Configuration.damage == itemData.GetValueOrDefault(CustomGunData.Keys.Damage, -1f)
                && Configuration.maxAmmo == itemData.GetValueOrDefault(CustomGunData.Keys.MaxAmmo, -1f)
                && Configuration.impulseStrength == itemData.GetValueOrDefault(CustomGunData.Keys.ImpulseStrength, -1f)
                && Configuration.recoilStrength == itemData.GetValueOrDefault(CustomGunData.Keys.RecoilStrength, -1f)
                && Configuration.fireAnimationTime == itemData.GetValueOrDefault(CustomGunData.Keys.AttackAnimationTime, -1f)
                && Configuration.attackCooldown == itemData.GetValueOrDefault(CustomGunData.Keys.AttackCooldown, -1f)
                && Configuration.radius == itemData.GetValueOrDefault(CustomGunData.Keys.Radius, -1f)
                && Configuration.fireSoundEffect == itemData.GetValueOrDefault(CustomGunData.Keys.FireSoundEffect, -1)
                && Configuration.fireSoundEffectVolume == itemData.GetValueOrDefault(CustomGunData.Keys.FireSoundEffectVolume, -1f)
                && Configuration.hitSoundEffect == itemData.GetValueOrDefault(CustomGunData.Keys.HitSoundEffect, -1)
                && Configuration.hitSoundEffectVolume == itemData.GetValueOrDefault(CustomGunData.Keys.HitSoundEffectVolume, -1f)
                && Configuration.movementSpeedWhileHeld == itemData.GetValueOrDefault(CustomGunData.Keys.MovementSpeedWhileHeld, -1f)
                && Configuration.fireMode == itemData.GetValueOrDefault(CustomGunData.Keys.FireMode, -1)
                && Configuration.muzzlePosition == itemData.GetVector3OrDefault(CustomGunData.Keys.MuzzlePosition, Vector3.negativeInfinity)
                && Configuration.muzzleDirection == itemData.GetVector3OrDefault(CustomGunData.Keys.MuzzleDirection, Vector3.negativeInfinity)
                && Configuration.muzzleFlareOnFire == itemData.GetValueOrDefault(CustomGunData.Keys.MuzzleFlareOnFire, defaultValue: false)
                && Configuration.muzzleFlareSize == itemData.GetValueOrDefault(CustomGunData.Keys.MuzzleFlareSize, -1f)
                && Configuration.muzzleFlareColor == itemData.GetColorOrDefault(CustomGunData.Keys.MuzzleFlareColor, new Color(-1f, -1f, -1f))
                && Configuration.thirdPersonCamera == itemData.GetValueOrDefault(CustomGunData.Keys.ThirdPersonCamera, defaultValue: false)
                && Configuration.smokeOnFire == itemData.GetValueOrDefault(CustomGunData.Keys.SmokeOnFire, defaultValue: false)
                && Configuration.shotsPerBurst == itemData.GetValueOrDefault(CustomGunData.Keys.ShotsPerBurst, -1f)
                && Configuration.burstCooldownBetweenShots == itemData.GetValueOrDefault(CustomGunData.Keys.BurstCooldownBetweenShots, -1f)
                && Configuration.projectilesPerShot == itemData.GetValueOrDefault(CustomGunData.Keys.ProjectilesPerShot, -1f)
                && Configuration.chargeEnabled == itemData.GetValueOrDefault(CustomGunData.Keys.ChargeEnabled, defaultValue: false)
                && Configuration.chargeTime == itemData.GetValueOrDefault(CustomGunData.Keys.ChargeTime, -1f)
                && Configuration.chargeSoundEffect == itemData.GetValueOrDefault(CustomGunData.Keys.ChargeSoundEffect, -1)
                && Configuration.chargeSoundEffectVolume == itemData.GetValueOrDefault(CustomGunData.Keys.ChargeSoundEffectVolume, -1f)
                && Configuration.chargeParticlesEnabled == itemData.GetValueOrDefault(CustomGunData.Keys.ChargeParticlesEnabled, defaultValue: false)
                && Configuration.chargeParticlesSize == itemData.GetValueOrDefault(CustomGunData.Keys.ChargeParticlesSize, -1f)
                && Configuration.chargeParticlesColor == itemData.GetColorOrDefault(CustomGunData.Keys.ChargeParticlesColor, new Color(-1f, -1f, -1f))
                && Configuration.chargeZoomEnabled == itemData.GetValueOrDefault(CustomGunData.Keys.ChargeZoomEnabled, defaultValue: false)
                && Configuration.chargeZoomAmmount == itemData.GetValueOrDefault(CustomGunData.Keys.ChargeZoomAmmount, -1f)
                && Configuration.chargeZoomTime == itemData.GetValueOrDefault(CustomGunData.Keys.ChargeZoomTime, -1f)
                && Configuration.range == itemData.GetValueOrDefault(CustomGunData.Keys.Range, -1f)
                && Configuration.projectileSpeed == itemData.GetValueOrDefault(CustomGunData.Keys.ProjectileSpeed, -1f)
                && Configuration.projectileSize == itemData.GetValueOrDefault(CustomGunData.Keys.ProjectileSize, -1f)
                && Configuration.projectileColor == itemData.GetColorOrDefault(CustomGunData.Keys.ProjectileColor, new Color(-1f, -1f, -1f))
                && Configuration.projectileTrailColor == itemData.GetColorOrDefault(CustomGunData.Keys.ProjectileTrailColor, new Color(-1f, -1f, -1f))
                && Configuration.sparksOnHit == itemData.GetValueOrDefault(CustomGunData.Keys.SparksOnHit, defaultValue: false)
                && Configuration.sparksSize == itemData.GetValueOrDefault(CustomGunData.Keys.SparksSize, -1f)
                && Configuration.sparksColor == itemData.GetColorOrDefault(CustomGunData.Keys.SparksColor, new Color(-1f, -1f, -1f));
        }

        protected override void InterruptFire()
        {
            base.InterruptFire();
            MVAvatarLocal mVAvatarLocal = owner.WorldObjectOwner as MVAvatarLocal;
            if (mVAvatarLocal == null)
            {
                return;
            }
            if (Configuration.movementSpeedWhileHeld != 8f)
            {
                mVAvatarLocal.AvatarMotor.WalkSpeedBase = 8f;
            }
            if (!Configuration.chargeEnabled)
            {
                return;
            }
            if (chargeRoutine != null)
            {
                Coroutines.Stop(chargeRoutine);
            }
            chargeRoutine = null;
            if (Configuration.chargeZoomEnabled)
            {
                MVGameControllerBase.MainCameraManager.MainCamera.fieldOfView = initialFOV;
                MVInputWrapper.MouseSensitivityModifier = initialMouseSensitivity;
            }
            if (Configuration.chargeParticlesEnabled)
            {
                chargeParticles.Stop();
            }
            chargeAudioPlayer.Stop();
            currentCharge = 0f;
        }

        public override void OnLeaveVehicleWithWeapon()
        {
            InterruptFire();
            canDoFOVZoom = false;
        }

        public override void OnEnterVehicleWithWeapon()
        {
            canDoFOVZoom = true;
        }

        private IEnumerator ChargeRoutine(int instigatorActorNr)
        {
            while (IsOnCooldown)
            {
                yield return null;
            }
            float chargeBeginTime = Time.time;
            float targetFieldOfView = (float)initialFOV - Configuration.chargeZoomAmmount;
            float targetMouseSensitivity = (float)initialMouseSensitivity * (targetFieldOfView / (float)initialFOV);
            chargeAudioPlayer.PlayClip(Configuration.chargeSoundEffect);
            if (Configuration.chargeParticlesEnabled)
            {
                chargeParticles.Play();
            }
            while (true)
            {
                float num = Time.time - chargeBeginTime;
                currentCharge = chargeCurve.Evaluate(num / Configuration.chargeTime);
                float t = chargeCurve.Evaluate(num / Configuration.chargeZoomTime);
                chargeAudioPlayer.SetPitch(Mathf.Clamp01(currentCharge) * 0.5f + 0.5f);
                if (owner.IsLocal && Configuration.chargeZoomEnabled && canDoFOVZoom)
                {
                    MVGameControllerBase.MainCameraManager.MainCamera.fieldOfView = Mathf.Lerp(initialFOV, targetFieldOfView, t);
                    MVInputWrapper.MouseSensitivityModifier = Mathf.Lerp(initialMouseSensitivity, targetMouseSensitivity, t);
                }
                else if (owner.IsLocal && Configuration.chargeZoomEnabled && !canDoFOVZoom)
                {
                    MVGameControllerBase.MainCameraManager.MainCamera.fieldOfView = initialFOV;
                    MVInputWrapper.MouseSensitivityModifier = initialMouseSensitivity;
                }
                if (Configuration.chargeParticlesEnabled)
                {
                    chargeParticles.time = currentCharge;
                }
                CustomGunData.FireMode fireMode = (CustomGunData.FireMode)Configuration.fireMode;
                if ((float)currentCharge >= 1f && (fireMode == CustomGunData.FireMode.Auto || fireMode == CustomGunData.FireMode.Burst))
                {
                    isFiring = true;
                    FireWithCharge(fireMode);
                }
                yield return null;
            }
        }
    }
}
