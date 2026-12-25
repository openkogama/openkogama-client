using Assets.Scripts.WorldObjectTypes.MeleeWeapon;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.MeleeWeapons
{
    public class MeleeWeaponSettings : MonoBehaviour, IHandleSettingChanged
    {
        private static readonly Vector2 NormalEditingCanvasSize = new Vector2(1150f, 860f);
        private static readonly Vector2 ColorEditingCanvasSize = new Vector2(800f, 700f);
        [SerializeField]
        private RectTransform canvas;
        [SerializeField]
        private SettingsBase settingsBase;
        [SerializeField]
        private SettingsInputField nameInputField;
        [SerializeField]
        private SettingsSlider weaponDamageSlider;
        [SerializeField]
        private SettingsInputFieldSlider weaponDamageInputSlider;
        [SerializeField]
        private SettingsSlider ImpulseStrengthSlider;
        [SerializeField]
        private SettingsInputFieldSlider ImpulseStrengthInputSlider;
        [SerializeField]
        private SettingsSlider RecoilStrengthSlider;
        [SerializeField]
        private SettingsInputFieldSlider RecoilStrengthInputSlider;
        [SerializeField]
        private SettingsSlider attackAnimationSlider;
        [SerializeField]
        private SettingsInputFieldSlider attackAnimationInputSlider;
        [SerializeField]
        private SettingsSlider attackCooldownSlider;
        [SerializeField]
        private SettingsInputFieldSlider attackCooldownInputSlider;
        [SerializeField]
        private SettingsSlider rangeSlider;
        [SerializeField]
        private SettingsInputFieldSlider rangeInputSlider;
        [SerializeField]
        private SettingsDropdown fireSoundEffectDropdown;
        [SerializeField]
        private SettingsDropdown hitSoundEffectDropdown;
        [SerializeField]
        private Image trailColorImage;
        [SerializeField]
        private Image hitEffectColorImage;
        [SerializeField]
        private GameObject colorPicker;
        [SerializeField]
        private Image colorPickerPreview;
        [SerializeField]
        private SettingsSlider colorR;
        [SerializeField]
        private SettingsSlider colorG;
        [SerializeField]
        private SettingsSlider colorB;
        [SerializeField]
        private SettingsSlider colorA;
        [SerializeField]
        private CustomItemAudioPlayer fireAudioPlayer;
        [SerializeField]
        private CustomItemAudioPlayer hitAudioPlayer;
        private Dictionary<object, object> data;
        private string editingColorKey = "";
        private Dictionary<object, object> itemData;

        public MeleeWeaponSettings() { }

        public void Initialize(int woID, GameObject root)
        {
            if (woID == -1)
            {
                data = MeleeWeaponData.DefaultData();
                itemData = (Dictionary<object, object>)data[MVPickupItemBase.ItemDataKey];
            }
            else
            {
                data = MVGameControllerBase.WOCM.GetWorldObjectClient(woID).Data;
                itemData = ReadWorldObjectItemData(data);
            }
            settingsBase.Initialize(woID, root, MVWorldObjectDocumentationType.MeleeWeapon);
            fireAudioPlayer = Instantiate(fireAudioPlayer, UnityEngine.Camera.main.transform);
            hitAudioPlayer = Instantiate(hitAudioPlayer, UnityEngine.Camera.main.transform);
            fireAudioPlayer.Initialize(MeleeWeaponData.fireSoundEffects);
            hitAudioPlayer.Initialize(MeleeWeaponData.hitSoundEffects);
            ValueTuple<float, float> damageMinMax = MeleeWeaponData.MinMaxValue(MeleeWeaponData.Keys.Damage);
            ValueTuple<float, float> impulseMinMax = MeleeWeaponData.MinMaxValue(MeleeWeaponData.Keys.ImpulseStrength);
            ValueTuple<float, float> recoilMinMax = MeleeWeaponData.MinMaxValue(MeleeWeaponData.Keys.RecoilStrength);
            ValueTuple<float, float> animationMinMax = MeleeWeaponData.MinMaxValue(MeleeWeaponData.Keys.AttackAnimationTime);
            ValueTuple<float, float> cooldownMinMax = MeleeWeaponData.MinMaxValue(MeleeWeaponData.Keys.AttackCooldown);
            ValueTuple<float, float> rangeMinMax = MeleeWeaponData.MinMaxValue(MeleeWeaponData.Keys.Range);
            List<int> fireSoundIndexes = new List<int>(MeleeWeaponData.fireSoundEffects.Length);
            for (int i = 0; i < MeleeWeaponData.fireSoundEffects.Length; i++)
            {
                fireSoundIndexes.Add(i);
            }
            List<int> hitSoundIndexes = new List<int>(MeleeWeaponData.hitSoundEffects.Length);
            for (int j = 0; j < MeleeWeaponData.hitSoundEffects.Length; j++)
            {
                hitSoundIndexes.Add(j);
            }
            nameInputField.Initialize(MeleeWeaponData.Keys.Name, (string)itemData[MeleeWeaponData.Keys.Name]);
            weaponDamageSlider.Initialize(MeleeWeaponData.Keys.Damage, (float)itemData[MeleeWeaponData.Keys.Damage], damageMinMax.Item1, damageMinMax.Item2);
            weaponDamageInputSlider.Initialize(MeleeWeaponData.Keys.Damage, (float)itemData[MeleeWeaponData.Keys.Damage]);
            ImpulseStrengthSlider.Initialize(MeleeWeaponData.Keys.ImpulseStrength, (float)itemData[MeleeWeaponData.Keys.ImpulseStrength], impulseMinMax.Item1, impulseMinMax.Item2);
            ImpulseStrengthInputSlider.Initialize(MeleeWeaponData.Keys.ImpulseStrength, (float)itemData[MeleeWeaponData.Keys.ImpulseStrength]);
            RecoilStrengthSlider.Initialize(MeleeWeaponData.Keys.RecoilStrength, (float)itemData[MeleeWeaponData.Keys.RecoilStrength], recoilMinMax.Item1, recoilMinMax.Item2);
            RecoilStrengthInputSlider.Initialize(MeleeWeaponData.Keys.RecoilStrength, (float)itemData[MeleeWeaponData.Keys.RecoilStrength]);
            attackAnimationSlider.Initialize(MeleeWeaponData.Keys.AttackAnimationTime, (float)itemData[MeleeWeaponData.Keys.AttackAnimationTime], animationMinMax.Item1, animationMinMax.Item2);
            attackAnimationInputSlider.Initialize(MeleeWeaponData.Keys.AttackAnimationTime, (float)itemData[MeleeWeaponData.Keys.AttackAnimationTime]);
            attackCooldownSlider.Initialize(MeleeWeaponData.Keys.AttackCooldown, (float)itemData[MeleeWeaponData.Keys.AttackCooldown], cooldownMinMax.Item1, cooldownMinMax.Item2);
            attackCooldownInputSlider.Initialize(MeleeWeaponData.Keys.AttackCooldown, (float)itemData[MeleeWeaponData.Keys.AttackCooldown]);
            rangeSlider.Initialize(MeleeWeaponData.Keys.Range, (float)itemData[MeleeWeaponData.Keys.Range], rangeMinMax.Item1, rangeMinMax.Item2);
            rangeInputSlider.Initialize(MeleeWeaponData.Keys.Range, (float)itemData[MeleeWeaponData.Keys.Range]);
            fireSoundEffectDropdown.Initialize(MeleeWeaponData.Keys.FireSoundEffect, (int)itemData[MeleeWeaponData.Keys.FireSoundEffect], MeleeWeaponData.fireSoundEffects, fireSoundIndexes);
            hitSoundEffectDropdown.Initialize(MeleeWeaponData.Keys.HitSoundEffect, (int)itemData[MeleeWeaponData.Keys.HitSoundEffect], MeleeWeaponData.hitSoundEffects, hitSoundIndexes);
            trailColorImage.color = itemData.GetColor(MeleeWeaponData.Keys.TrailColor);
            hitEffectColorImage.color = itemData.GetColor(MeleeWeaponData.Keys.HitEffectColor);
        }

        public void OnSettingChanged(string key, object value)
        {
            if (string.IsNullOrEmpty(key))
            {
                return;
            }
            if (key.Length > 5 && key.Substring(0, 5) == "color")
            {
                UpdateColorPickerPreview();
                return;
            }
            itemData[key] = value;
            settingsBase.OnSettingChanged(MVPickupItemBase.ItemDataKey, itemData);
        }

        private Dictionary<object, object> ReadWorldObjectItemData(Dictionary<object, object> woData)
        {
            Dictionary<object, object> result = MeleeWeaponData.DefaultItemData();
            if (!woData.ContainsKey(MVPickupItemBase.ItemDataKey))
            {
                woData.Add(MVPickupItemBase.ItemDataKey, itemData);
                return itemData;
            }
            Dictionary<object, object> storedData = (Dictionary<object, object>)woData[MVPickupItemBase.ItemDataKey];
            result[MeleeWeaponData.Keys.Name] = storedData.GetValueOrDefault(MeleeWeaponData.Keys.Name, (string)result[MeleeWeaponData.Keys.Name]);
            result[MeleeWeaponData.Keys.Damage] = storedData.GetValueOrDefault(MeleeWeaponData.Keys.Damage, (float)result[MeleeWeaponData.Keys.Damage]);
            result[MeleeWeaponData.Keys.ImpulseStrength] = storedData.GetValueOrDefault(MeleeWeaponData.Keys.ImpulseStrength, (float)result[MeleeWeaponData.Keys.ImpulseStrength]);
            result[MeleeWeaponData.Keys.RecoilStrength] = storedData.GetValueOrDefault(MeleeWeaponData.Keys.RecoilStrength, (float)result[MeleeWeaponData.Keys.RecoilStrength]);
            result[MeleeWeaponData.Keys.AttackAnimationTime] = storedData.GetValueOrDefault(MeleeWeaponData.Keys.AttackAnimationTime, (float)result[MeleeWeaponData.Keys.AttackAnimationTime]);
            result[MeleeWeaponData.Keys.AttackCooldown] = storedData.GetValueOrDefault(MeleeWeaponData.Keys.AttackCooldown, (float)result[MeleeWeaponData.Keys.AttackCooldown]);
            result[MeleeWeaponData.Keys.Range] = storedData.GetValueOrDefault(MeleeWeaponData.Keys.Range, (float)result[MeleeWeaponData.Keys.Range]);
            result[MeleeWeaponData.Keys.FireSoundEffect] = storedData.GetValueOrDefault(MeleeWeaponData.Keys.FireSoundEffect, (int)result[MeleeWeaponData.Keys.FireSoundEffect]);
            result[MeleeWeaponData.Keys.HitSoundEffect] = storedData.GetValueOrDefault(MeleeWeaponData.Keys.HitSoundEffect, (int)result[MeleeWeaponData.Keys.HitSoundEffect]);
            result[MeleeWeaponData.Keys.TrailColor] = storedData.GetValueOrDefault(MeleeWeaponData.Keys.TrailColor, (float[])result[MeleeWeaponData.Keys.TrailColor]);
            result[MeleeWeaponData.Keys.HitEffectColor] = storedData.GetValueOrDefault(MeleeWeaponData.Keys.HitEffectColor, (float[])result[MeleeWeaponData.Keys.HitEffectColor]);
            return result;
        }

        public void OnColorPressed(string colorKey)
        {
            Color color = itemData.GetColorOrDefault(colorKey, MeleeWeaponData.DefaultColor(colorKey));
            colorR.Initialize("colorR", color.r, 0f, 1f);
            colorG.Initialize("colorG", color.g, 0f, 1f);
            colorB.Initialize("colorB", color.b, 0f, 1f);
            colorA.Initialize("colorA", color.a, 0f, 1f);
            colorPickerPreview.color = color;
            editingColorKey = colorKey;
            colorPicker.SetActive(true);
            canvas.sizeDelta = ColorEditingCanvasSize;
        }

        private void UpdateColorPickerPreview()
        {
            colorPickerPreview.color = new Color(colorR.Value, colorG.Value, colorB.Value, colorA.Value);
        }

        public void OnColorEdited()
        {
            Image image = ((editingColorKey == MeleeWeaponData.Keys.TrailColor) ? trailColorImage : hitEffectColorImage);
            Color color = new Color(colorR.Value, colorG.Value, colorB.Value, colorA.Value);
            image.color = color;
            itemData.SetColor(editingColorKey, color);
            settingsBase.OnSettingChanged(MVPickupItemBase.ItemDataKey, itemData);
            editingColorKey = "";
            colorPicker.SetActive(false);
            canvas.sizeDelta = NormalEditingCanvasSize;
        }

        public void OnClickPreviewSound(string soundCategory, int index)
        {
            if (index == -1)
            {
                if (soundCategory == "FireSound")
                {
                    index = (int)itemData[MeleeWeaponData.Keys.FireSoundEffect];
                }
                else if (soundCategory == "HitSound")
                {
                    index = (int)itemData[MeleeWeaponData.Keys.HitSoundEffect];
                }
                else
                {
                    index = 0;
                }
            }
            if (soundCategory == "FireSound")
            {
                if (fireAudioPlayer.IsClipLooped(index))
                {
                    fireAudioPlayer.PlayClipFraction(index, 0.75f);
                }
                else
                {
                    fireAudioPlayer.PlayClip(index);
                }
            }
            else if (soundCategory == "HitSound")
            {
                hitAudioPlayer.PlayClip(index);
            }
        }
    }
}
