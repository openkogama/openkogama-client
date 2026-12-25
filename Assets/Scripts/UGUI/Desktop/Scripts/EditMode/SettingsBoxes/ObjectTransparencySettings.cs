using WorldObjectTypes.MVObjectTransparency;
using System.Globalization;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes
{
    public class ObjectTransparencySettings : MonoBehaviour, IHandleSettingChanged
    {
        [SerializeField]
        private SettingsBase settingsBase;
        [SerializeField]
        private SettingsToggle toggle;
        [SerializeField]
        private SettingsSlider alphaSlider;
        [SerializeField]
        private SettingsInputFieldSlider alphaInputField;

        public ObjectTransparencySettings() { }

        public void Initialize(int woID, GameObject root)
        {
            settingsBase.Initialize(woID, root, MVWorldObjectDocumentationType.ModelTransparency);
            Dictionary<object, object> data;
            if (woID == -1)
            {
                data = ObjectTransparencyData.DefaultValues;
            }
            else
            {
                data = ReadWorldObjectData(MVGameControllerBase.WOCM.GetWorldObjectClient(woID).Data);
            }
            toggle.Initialize(ObjectTransparencyData.Keys.ShowOutline, (bool)data[ObjectTransparencyData.Keys.ShowOutline]);
            alphaSlider.Initialize(ObjectTransparencyData.Keys.Alpha, (float)data[ObjectTransparencyData.Keys.Alpha] * 100f, 0f, 100f);
            alphaInputField.Initialize(ObjectTransparencyData.Keys.Alpha, (float)data[ObjectTransparencyData.Keys.Alpha] * 100f);
        }

        private Dictionary<object, object> ReadWorldObjectData(Dictionary<object, object> woData)
        {
            Dictionary<object, object> data = ObjectTransparencyData.DefaultValues;
            if (woData.TryGetValue(ObjectTransparencyData.Keys.ShowOutline, out object showOutline))
            {
                data[ObjectTransparencyData.Keys.ShowOutline] = showOutline;
            }
            if (woData.TryGetValue(ObjectTransparencyData.Keys.Alpha, out object alpha))
            {
                data[ObjectTransparencyData.Keys.Alpha] = alpha;
            }
            return data;
        }

        public void OnSettingChanged(string key, object value)
        {
            if (key == ObjectTransparencyData.Keys.Alpha)
            {
                value = Convert.ToSingle(value, CultureInfo.InvariantCulture) / 100f;
            }
            settingsBase.OnSettingChanged(key, value);
        }
    }
}
