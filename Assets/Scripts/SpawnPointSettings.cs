using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class SpawnPointSettings : MonoBehaviour, IHandleSettingChanged
{
    [SerializeField]
    private SettingsBase settingsBase;
    [SerializeField]
    private SettingsToggle toggle;

    public SpawnPointSettings() { }

    public void Initialize(int woID, GameObject root)
    {
        MVSpawnPoint mVSpawnPoint = (MVSpawnPoint)MVGameControllerBase.WOCM.GetWorldObjectClient(woID);
        settingsBase.Initialize(mVSpawnPoint.Id, root, mVSpawnPoint.DocumentationType);
        Dictionary<object, object> data = mVSpawnPoint.Data;
        if (!data.ContainsKey("onlyFirstSpawn"))
        {
            data.Add("onlyFirstSpawn", false);
            settingsBase.OnSettingChanged("onlyFirstSpawn", false);
        }
        toggle.Initialize("onlyFirstSpawn", (bool)data["onlyFirstSpawn"]);
    }

    public void OnSettingChanged(string key, object value)
    {
        settingsBase.OnSettingChanged(key, value);
    }
}
