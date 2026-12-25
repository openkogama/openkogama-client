using MV.Common;
using System;
using System.Collections.Generic;
using Assets.Scripts.WorldObjectTypes.CustomGun;
using Assets.UGUI.Desktop.Scripts.EditMode.SettingsBoxes;
using UnityEngine;
using UnityEngine.UI;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.CustomGuns
{
    public class CustomGunSettings : SettingsUI
    {
        [Header("Gun settings serialized fields")]
        [SerializeField]
        [Space(10f)]
        private GameObject chargeSettingsContent;
        [SerializeField]
        private GameObject projectileSettingsContent;
        [SerializeField]
        [Space(20f)]
        private SettingsInputField nameInputField;
        [SerializeField]
        [Space(10f)]
        private SettingsToggle muzzleFlareOnFireToggle;
        [SerializeField]
        private SettingsToggle thirdPersonCameraToggle;
        [SerializeField]
        private SettingsToggle smokeOnFireToggle;
        [SerializeField]
        [Space(10f)]
        private SettingsDropdown fireModeDropdown;
        [SerializeField]
        private SettingsDropdown fireSoundEffectDropdown;
        [SerializeField]
        [Space(10f)]
        private SettingsInputFieldSlider weaponDamageInputSlider;
        [SerializeField]
        private SettingsInputFieldSlider maxAmmoInputSlider;
        [SerializeField]
        private SettingsInputFieldSlider impulseStrengthInputSlider;
        [SerializeField]
        private SettingsInputFieldSlider recoilStrengthInputSlider;
        [SerializeField]
        private SettingsInputFieldSlider attackAnimationInputSlider;
        [SerializeField]
        private SettingsInputFieldSlider attackCooldownInputSlider;
        [SerializeField]
        private SettingsInputFieldSlider spreadInputSlider;
        [SerializeField]
        private SettingsInputFieldSlider movementSpeedInputSlider;
        [SerializeField]
        private SettingsInputFieldSlider shotsPerBurstInputSlider;
        [SerializeField]
        private SettingsInputFieldSlider burstCooldownBetweenShotsInputSlider;
        [SerializeField]
        private SettingsInputFieldSlider projectilesPerShotInputSlider;
        [SerializeField]
        private SettingsInputFieldSlider muzzleFlareSizeInputSlider;
        [SerializeField]
        private SettingsInputFieldSlider fireSoundVolumeInputSlider;
        [SerializeField]
        [Space(10f)]
        private Image muzzleFlareColorImage;
        [Header("Charge settings serialized fields")]
        [SerializeField]
        [Space(20f)]
        [Space(10f)]
        private SettingsToggle chargeEnabledToggle;
        [SerializeField]
        private SettingsToggle chargeParticlesToggle;
        [SerializeField]
        private SettingsToggle chargeZoomToggle;
        [SerializeField]
        [Space(10f)]
        private SettingsDropdown chargeSoundEffectDropdown;
        [SerializeField]
        [Space(10f)]
        private SettingsInputFieldSlider chargeTimeInputSlider;
        [SerializeField]
        private SettingsInputFieldSlider chargeSoundVolumeInputSlider;
        [SerializeField]
        private SettingsInputFieldSlider chargeZoomAmmountInputSlider;
        [SerializeField]
        private SettingsInputFieldSlider chargeParticlesSizeInputSlider;
        [SerializeField]
        private SettingsInputFieldSlider chargeZoomTimeInputSlider;
        [SerializeField]
        [Space(10f)]
        private Image chargeParticlesColorImage;
        [Header("Projectile settings serialized fields")]
        [SerializeField]
        [Space(20f)]
        [Space(10f)]
        private SettingsToggle sparksOnHitToggle;
        [SerializeField]
        [Space(10f)]
        private SettingsDropdown hitSoundEffectDropdown;
        [SerializeField]
        [Space(10f)]
        private SettingsInputFieldSlider rangeInputSlider;
        [SerializeField]
        private SettingsInputFieldSlider projectileSpeedInputSlider;
        [SerializeField]
        private SettingsInputFieldSlider projectileSizeInputSlider;
        [SerializeField]
        private SettingsInputFieldSlider hitSoundVolumeInputSlider;
        [SerializeField]
        private SettingsInputFieldSlider sparksSizeInputSlider;
        [SerializeField]
        [Space(10f)]
        private Image projectileColorImage;
        [SerializeField]
        private Image projectileTrailColorImage;
        [SerializeField]
        private Image sparksColorImage;
        [SerializeField]
        [Space(10f)]
        private CustomItemAudioPlayer fireAudioPlayer;
        [SerializeField]
        private CustomItemAudioPlayer chargeAudioPlayer;
        [SerializeField]
        private CustomItemAudioPlayer hitAudioPlayer;

        protected override Vector2 NormalEditingCanvasSize => new Vector2(2000f, 1130f);
        protected Vector2 ChargeSettingsCanvasSize => new Vector2(1710f, 1020f);
        protected Vector2 ProjectileSettingsCanvasSize => new Vector2(1300f, 1100f);
        protected override Dictionary<object, object> DefaultItemData => CustomGunData.DefaultItemData();

        public CustomGunSettings() { }

        public override void Initialize(int woID, GameObject root)
        {
            if (woID == -1)
            {
                data = new Dictionary<object, object>
                {
                    { "itemData", CustomGunData.DefaultItemData() },
                    { "itemType", AvatarItemType.CustomGun }
                };
                itemData = (Dictionary<object, object>)data["itemData"];
            }
            else
            {
                data = MVGameControllerBase.WOCM.GetWorldObjectClient(woID).Data;
                itemData = ReadWorldObjectItemData(data);
            }
            fireAudioPlayer = Instantiate(fireAudioPlayer, UnityEngine.Camera.main.transform);
            chargeAudioPlayer = Instantiate(chargeAudioPlayer, UnityEngine.Camera.main.transform);
            hitAudioPlayer = Instantiate(hitAudioPlayer, UnityEngine.Camera.main.transform);
            fireAudioPlayer.Initialize(CustomGunData.fireSoundEffects);
            chargeAudioPlayer.Initialize(CustomGunData.chargeSoundEffects);
            hitAudioPlayer.Initialize(CustomGunData.hitSoundEffects);
            settingsBase.Initialize(woID, root, MVWorldObjectDocumentationType.CustomGun);
            nameInputField.Initialize(CustomGunData.Keys.Name, (string)itemData[CustomGunData.Keys.Name]);
            weaponDamageInputSlider.Initialize(CustomGunData.Keys.Damage, itemData, CustomGunData.MinMaxValue);
            maxAmmoInputSlider.Initialize(CustomGunData.Keys.MaxAmmo, itemData, CustomGunData.MinMaxValue);
            impulseStrengthInputSlider.Initialize(CustomGunData.Keys.ImpulseStrength, itemData, CustomGunData.MinMaxValue);
            recoilStrengthInputSlider.Initialize(CustomGunData.Keys.RecoilStrength, itemData, CustomGunData.MinMaxValue);
            attackAnimationInputSlider.Initialize(CustomGunData.Keys.AttackAnimationTime, itemData, CustomGunData.MinMaxValue);
            attackCooldownInputSlider.Initialize(CustomGunData.Keys.AttackCooldown, itemData, CustomGunData.MinMaxValue);
            spreadInputSlider.Initialize(CustomGunData.Keys.Radius, itemData, CustomGunData.MinMaxValue);
            fireSoundVolumeInputSlider.Initialize(CustomGunData.Keys.FireSoundEffectVolume, itemData, CustomGunData.MinMaxValue);
            hitSoundVolumeInputSlider.Initialize(CustomGunData.Keys.HitSoundEffectVolume, itemData, CustomGunData.MinMaxValue);
            movementSpeedInputSlider.Initialize(CustomGunData.Keys.MovementSpeedWhileHeld, itemData, CustomGunData.MinMaxValue);
            shotsPerBurstInputSlider.Initialize(CustomGunData.Keys.ShotsPerBurst, itemData, CustomGunData.MinMaxValue);
            burstCooldownBetweenShotsInputSlider.Initialize(CustomGunData.Keys.BurstCooldownBetweenShots, itemData, CustomGunData.MinMaxValue);
            muzzleFlareSizeInputSlider.Initialize(CustomGunData.Keys.MuzzleFlareSize, itemData, CustomGunData.MinMaxValue);
            projectilesPerShotInputSlider.Initialize(CustomGunData.Keys.ProjectilesPerShot, itemData, CustomGunData.MinMaxValue);
            chargeTimeInputSlider.Initialize(CustomGunData.Keys.ChargeTime, itemData, CustomGunData.MinMaxValue);
            chargeSoundVolumeInputSlider.Initialize(CustomGunData.Keys.ChargeSoundEffectVolume, itemData, CustomGunData.MinMaxValue);
            chargeZoomAmmountInputSlider.Initialize(CustomGunData.Keys.ChargeZoomAmmount, itemData, CustomGunData.MinMaxValue);
            chargeZoomTimeInputSlider.Initialize(CustomGunData.Keys.ChargeZoomTime, itemData, CustomGunData.MinMaxValue);
            chargeParticlesSizeInputSlider.Initialize(CustomGunData.Keys.ChargeParticlesSize, itemData, CustomGunData.MinMaxValue);
            rangeInputSlider.Initialize(CustomGunData.Keys.Range, itemData, CustomGunData.MinMaxValue);
            projectileSpeedInputSlider.Initialize(CustomGunData.Keys.ProjectileSpeed, itemData, CustomGunData.MinMaxValue);
            projectileSizeInputSlider.Initialize(CustomGunData.Keys.ProjectileSize, itemData, CustomGunData.MinMaxValue);
            sparksSizeInputSlider.Initialize(CustomGunData.Keys.SparksSize, itemData, CustomGunData.MinMaxValue);
            fireModeDropdown.Initialize(CustomGunData.Keys.FireMode, (int)itemData[CustomGunData.Keys.FireMode], CustomGunData.fireModes, GetAcceptableIndexes(CustomGunData.fireModes.Length));
            chargeSoundEffectDropdown.Initialize(CustomGunData.Keys.ChargeSoundEffect, (int)itemData[CustomGunData.Keys.ChargeSoundEffect], CustomGunData.chargeSoundEffects, GetAcceptableIndexes(CustomGunData.chargeSoundEffects.Length));
            fireSoundEffectDropdown.Initialize(CustomGunData.Keys.FireSoundEffect, (int)itemData[CustomGunData.Keys.FireSoundEffect], CustomGunData.fireSoundEffects, GetAcceptableIndexes(CustomGunData.fireSoundEffects.Length));
            hitSoundEffectDropdown.Initialize(CustomGunData.Keys.HitSoundEffect, (int)itemData[CustomGunData.Keys.HitSoundEffect], CustomGunData.hitSoundEffects, GetAcceptableIndexes(CustomGunData.hitSoundEffects.Length));
            thirdPersonCameraToggle.Initialize(CustomGunData.Keys.ThirdPersonCamera, (bool)itemData[CustomGunData.Keys.ThirdPersonCamera]);
            muzzleFlareOnFireToggle.Initialize(CustomGunData.Keys.MuzzleFlareOnFire, (bool)itemData[CustomGunData.Keys.MuzzleFlareOnFire]);
            smokeOnFireToggle.Initialize(CustomGunData.Keys.SmokeOnFire, (bool)itemData[CustomGunData.Keys.SmokeOnFire]);
            chargeEnabledToggle.Initialize(CustomGunData.Keys.ChargeEnabled, (bool)itemData[CustomGunData.Keys.ChargeEnabled]);
            chargeParticlesToggle.Initialize(CustomGunData.Keys.ChargeParticlesEnabled, (bool)itemData[CustomGunData.Keys.ChargeParticlesEnabled]);
            chargeZoomToggle.Initialize(CustomGunData.Keys.ChargeZoomEnabled, (bool)itemData[CustomGunData.Keys.ChargeZoomEnabled]);
            sparksOnHitToggle.Initialize(CustomGunData.Keys.SparksOnHit, (bool)itemData[CustomGunData.Keys.SparksOnHit]);
            muzzleFlareColorImage.color = itemData.GetColor(CustomGunData.Keys.MuzzleFlareColor);
            chargeParticlesColorImage.color = itemData.GetColor(CustomGunData.Keys.ChargeParticlesColor);
            projectileColorImage.color = itemData.GetColor(CustomGunData.Keys.ProjectileColor);
            projectileTrailColorImage.color = itemData.GetColor(CustomGunData.Keys.ProjectileTrailColor);
            sparksColorImage.color = itemData.GetColor(CustomGunData.Keys.SparksColor);
            OnSettingsChangedStateUpdate();
        }

        public override void OnSettingChanged(string key, object value)
        {
            base.OnSettingChanged(key, value);
            OnSettingsChangedStateUpdate();
        }

        private void OnSettingsChangedStateUpdate()
        {
            if ((float)itemData[CustomGunData.Keys.MaxAmmo] >= 999f)
            {
                maxAmmoInputSlider.SetText(SettingsBase.InfinitySign);
            }
            bool fireSoundOn = (int)itemData[CustomGunData.Keys.FireSoundEffect] > 0;
            fireSoundVolumeInputSlider.transform.parent.gameObject.SetActive(fireSoundOn);
            bool isBurst = (CustomGunData.FireMode)itemData[CustomGunData.Keys.FireMode] == CustomGunData.FireMode.Burst;
            shotsPerBurstInputSlider.transform.parent.gameObject.SetActive(isBurst);
            burstCooldownBetweenShotsInputSlider.transform.parent.gameObject.SetActive(isBurst);
            bool muzzleFlareOn = (bool)itemData[CustomGunData.Keys.MuzzleFlareOnFire];
            muzzleFlareSizeInputSlider.transform.parent.gameObject.SetActive(muzzleFlareOn);
            muzzleFlareColorImage.transform.parent.parent.gameObject.SetActive(muzzleFlareOn);
            bool chargeEnabled = (bool)itemData[CustomGunData.Keys.ChargeEnabled];
            bool chargeParticlesEnabled = (bool)itemData[CustomGunData.Keys.ChargeParticlesEnabled];
            bool chargeZoomEnabled = (bool)itemData[CustomGunData.Keys.ChargeZoomEnabled];
            bool chargeSoundOn = (int)itemData[CustomGunData.Keys.ChargeSoundEffect] > 0;
            chargeTimeInputSlider.transform.parent.gameObject.SetActive(chargeEnabled);
            chargeSoundEffectDropdown.transform.parent.gameObject.SetActive(chargeEnabled);
            chargeSoundVolumeInputSlider.transform.parent.gameObject.SetActive(chargeEnabled && chargeSoundOn);
            chargeParticlesToggle.gameObject.SetActive(chargeEnabled);
            chargeParticlesSizeInputSlider.transform.parent.gameObject.SetActive(chargeEnabled && chargeParticlesEnabled);
            chargeParticlesColorImage.transform.parent.parent.gameObject.SetActive(chargeEnabled && chargeParticlesEnabled);
            chargeZoomToggle.gameObject.SetActive(chargeEnabled);
            chargeZoomAmmountInputSlider.transform.parent.gameObject.SetActive(chargeEnabled && chargeZoomEnabled);
            chargeZoomTimeInputSlider.transform.parent.gameObject.SetActive(chargeEnabled && chargeZoomEnabled);
            bool hitSoundOn = (int)itemData[CustomGunData.Keys.HitSoundEffect] > 0;
            hitSoundVolumeInputSlider.transform.parent.gameObject.SetActive(hitSoundOn);
            bool sparksOn = (bool)itemData[CustomGunData.Keys.SparksOnHit];
            sparksSizeInputSlider.transform.parent.gameObject.SetActive(sparksOn);
            sparksColorImage.transform.parent.parent.gameObject.SetActive(sparksOn);
        }

        protected override Dictionary<object, object> ReadWorldObjectItemData(Dictionary<object, object> woData)
        {
            itemData = DefaultItemData;
            if (!woData.ContainsKey("itemData"))
            {
                woData.Add("itemData", itemData);
                return itemData;
            }
            Dictionary<object, object> hashtable = (Dictionary<object, object>)woData["itemData"];
            foreach (string key in CustomGunData.Keys.GetKeys())
            {
                itemData[key] = hashtable.GetValueOrDefault<object>(key, itemData[key]);
            }
            return itemData;
        }

        public override void OnColorPressed(string colorKey)
        {
            Color color = itemData.GetColorOrDefault(colorKey, DefaultItemData.GetColorOrDefault(colorKey));
            colorR.Initialize("colorR", color.r, 0f, 1f);
            colorG.Initialize("colorG", color.g, 0f, 1f);
            colorB.Initialize("colorB", color.b, 0f, 1f);
            colorA.Initialize("colorA", color.a, 0f, 1f);
            colorPickerPreview.color = color;
            colorText.text = TM._(colorKey.AddSpacesToSentence());
            editingColorKey = colorKey;
            switch (colorKey)
            {
                case CustomGunData.Keys.MuzzleFlareColor:
                    content.SetActive(false);
                    break;
                case CustomGunData.Keys.ChargeParticlesColor:
                    chargeSettingsContent.SetActive(false);
                    break;
                case CustomGunData.Keys.ProjectileColor:
                case CustomGunData.Keys.ProjectileTrailColor:
                case CustomGunData.Keys.SparksColor:
                    projectileSettingsContent.SetActive(false);
                    break;
                default:
                    throw new NotImplementedException();
            }
            colorPicker.SetActive(true);
            canvas.sizeDelta = ColorEditingCanvasSize;
        }

        public override void OnColorEdited()
        {
            Image colorImage;
            GameObject settingsContent;
            Vector2 canvasSize;
            switch (editingColorKey)
            {
                case CustomGunData.Keys.MuzzleFlareColor:
                    colorImage = muzzleFlareColorImage;
                    settingsContent = content;
                    canvasSize = NormalEditingCanvasSize;
                    break;
                case CustomGunData.Keys.ChargeParticlesColor:
                    colorImage = chargeParticlesColorImage;
                    settingsContent = chargeSettingsContent;
                    canvasSize = ChargeSettingsCanvasSize;
                    break;
                case CustomGunData.Keys.ProjectileColor:
                    colorImage = projectileColorImage;
                    settingsContent = projectileSettingsContent;
                    canvasSize = ProjectileSettingsCanvasSize;
                    break;
                case CustomGunData.Keys.ProjectileTrailColor:
                    colorImage = projectileTrailColorImage;
                    settingsContent = projectileSettingsContent;
                    canvasSize = ProjectileSettingsCanvasSize;
                    break;
                case CustomGunData.Keys.SparksColor:
                    colorImage = sparksColorImage;
                    settingsContent = projectileSettingsContent;
                    canvasSize = ProjectileSettingsCanvasSize;
                    break;
                default:
                    throw new NotImplementedException();
            }
            Color color = new Color(colorR.Value, colorG.Value, colorB.Value, colorA.Value);
            colorImage.color = color;
            settingsContent.SetActive(true);
            colorPicker.SetActive(false);
            canvas.sizeDelta = canvasSize;
            itemData.SetColor(editingColorKey, color);
            settingsBase.OnSettingChanged("itemData", itemData);
            editingColorKey = "";
        }

        public void OnChargeSettingsOpen()
        {
            content.SetActive(false);
            chargeSettingsContent.SetActive(true);
            canvas.sizeDelta = ChargeSettingsCanvasSize;
        }

        public void OnChargeSettingsClose()
        {
            content.SetActive(true);
            chargeSettingsContent.SetActive(false);
            canvas.sizeDelta = NormalEditingCanvasSize;
        }

        public void OnProjectileSettingsOpen()
        {
            content.SetActive(false);
            projectileSettingsContent.SetActive(true);
            canvas.sizeDelta = ProjectileSettingsCanvasSize;
        }

        public void OnProjectileSettingsClose()
        {
            content.SetActive(true);
            projectileSettingsContent.SetActive(false);
            canvas.sizeDelta = NormalEditingCanvasSize;
        }

        public void OnClickPreviewSound(string soundCategory, int index)
        {
            if (index == -1)
            {
                switch (soundCategory)
                {
                    case "FireSound":
                        index = (int)itemData[CustomGunData.Keys.FireSoundEffect];
                        break;
                    case "ChargeSound":
                        index = (int)itemData[CustomGunData.Keys.ChargeSoundEffect];
                        break;
                    case "HitSound":
                        index = (int)itemData[CustomGunData.Keys.HitSoundEffect];
                        break;
                    default:
                        index = 0;
                        break;
                }
            }
            switch (soundCategory)
            {
                case "FireSound":
                    if (fireAudioPlayer.IsClipLooped(index))
                    {
                        fireAudioPlayer.PlayClipFraction(index, 0.75f);
                    }
                    else
                    {
                        fireAudioPlayer.PlayClip(index);
                    }
                    break;
                case "ChargeSound":
                    chargeAudioPlayer.PlayClipFraction(index, 0.75f);
                    break;
                case "HitSound":
                    hitAudioPlayer.PlayClip(index);
                    break;
            }
        }

        private void OnDestroy()
        {
            Destroy(fireAudioPlayer.gameObject);
            Destroy(chargeAudioPlayer.gameObject);
            Destroy(hitAudioPlayer.gameObject);
        }
    }
}
