using Assets.Scripts.WorldObjectTypes.MVDoor;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Doors
{
    public class DoorSettings : MonoBehaviour, IHandleSettingChanged
    {
        [SerializeField]
        private SettingsBase settingsBase;
        [SerializeField]
        private SettingsInputField nameInputField;
        [SerializeField]
        private SettingsToggle toggleBeginOpen;
        [SerializeField]
        private SettingsToggle togglePlayersCanOpen;
        [SerializeField]
        private SettingsToggle toggleReverseOpenDirection;

        public DoorSettings() { }

        public void Initialize(int woID, GameObject root)
        {
            Dictionary<object, object> data;
            if (woID == -1)
            {
                data = DoorData.DefaultData(DoorType.Door);
            }
            else
            {
                data = ReadWorldObjectData(MVGameControllerBase.WOCM.GetWorldObjectClient(woID).Data);
            }
            settingsBase.Initialize(woID, root, (MVWorldObjectDocumentationType)data[DoorData.Keys.DocType]);
            nameInputField.Initialize(DoorData.Keys.Name, (string)data[DoorData.Keys.Name]);
            toggleBeginOpen.Initialize(DoorData.Keys.BeginOpen, (bool)data[DoorData.Keys.BeginOpen]);
            togglePlayersCanOpen.Initialize(DoorData.Keys.PlayersCanOpen, (bool)data[DoorData.Keys.PlayersCanOpen]);
            toggleReverseOpenDirection.Initialize(DoorData.Keys.ReverseOpenDirection, (bool)data[DoorData.Keys.ReverseOpenDirection]);
        }

        public void OnSettingChanged(string key, object value)
        {
            settingsBase.OnSettingChanged(key, value);
        }

        private Dictionary<object, object> ReadWorldObjectData(Dictionary<object, object> woData)
        {
            if (!woData.TryGetValue(DoorData.Keys.DoorType, out object doorType))
            {
                Debug.LogError("Door has no set type");
                doorType = DoorType.Door;
            }
            Dictionary<object, object> data = DoorData.DefaultData((DoorType)doorType);
            if (woData.TryGetValue(DoorData.Keys.Name, out object name))
            {
                data[DoorData.Keys.Name] = name;
            }
            if (woData.TryGetValue(DoorData.Keys.BeginOpen, out object beginOpen))
            {
                data[DoorData.Keys.BeginOpen] = beginOpen;
            }
            if (woData.TryGetValue(DoorData.Keys.PlayersCanOpen, out object playersCanOpen))
            {
                data[DoorData.Keys.PlayersCanOpen] = playersCanOpen;
            }
            if (woData.TryGetValue(DoorData.Keys.ReverseOpenDirection, out object reverseOpenDirection))
            {
                data[DoorData.Keys.ReverseOpenDirection] = reverseOpenDirection;
            }
            if (woData.TryGetValue(DoorData.Keys.OpenValue, out object openValue))
            {
                data[DoorData.Keys.OpenValue] = openValue;
            }
            if (woData.TryGetValue(DoorData.Keys.CloseValue, out object closeValue))
            {
                data[DoorData.Keys.CloseValue] = closeValue;
            }
            if (woData.TryGetValue(DoorData.Keys.ToggleTime, out object toggleTime))
            {
                data[DoorData.Keys.ToggleTime] = toggleTime;
            }
            return data;
        }
    }
}
