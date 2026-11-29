using System;
using System.Collections.Generic;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.Client;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes;
using MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.GameBoosterSettings;
using MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.GameOptions;

public class MVGameOptionDataObject : MVWorldObjectClient
{
    private readonly SettingsReporter setttingsReporter;
    private readonly SettingsManager settingsManager;

    public GameBoosterSettingsManager GameBoosterSettingsManager { get => default; }
    public GameOptionSettingsManager GameOptionSettingsManager { get => default; }

    public MVGameOptionDataObject(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(Dictionary<int, MVWorldObjectClient>)) { }

    public void UpdateSetting(KogamaSettingWrapperBase obj) { }
    public void RemoveSetting(KogamaSettingWrapperBase obj) { }
    public void Submit() { }
    public override void PartialUpdateWOData(Dictionary<object, object> woData) { }
    public override void PartialRemoveFromWOData(Dictionary<object, object> entriesToRemove) { }
    private void PartialDataRemove(int arg1, Dictionary<object, object> arg2) { }
    private void PartialDataUpdate(int arg1, Dictionary<object, object> arg2) { }
}
