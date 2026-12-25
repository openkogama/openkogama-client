using TMPro;
using Assets.Scripts.WorldObjectTypes.MVTextMsg;
using System;
using System.Collections.Generic;
using UnityEngine;

public class MVTextMsg : MVLogicObject, ILogicWorldObject
{
    private const float StoredFontSizeValueToTMPFontSize = 1.625f;
    private readonly Bounds localBounds;
    private readonly MVTextMsgObject msgObject;

    public override MVWorldObjectDocumentationType DocumentationType => MVWorldObjectDocumentationType.Text;
    public override bool HasInputConnector => true;
    public override bool HasOutputConnector => false;
    public override Vector3 InputConnectorOffset => new Vector3(-1f, 0f, 0.51f);
    protected override bool HasVisualsInPlaymode => true;
    public IInputSignalReceiver InputSignalReceiver { get; private set; }

    public MVTextMsg(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
        : base(data, PrefabPool.Instance.MVTextMsgPrefab, worldObjects)
    {
        interactionFlags |= InteractionFlags.CanResetLogic;
        interactionFlags |= InteractionFlags.HasSettings;
        msgObject = (MVTextMsgObject)component;
        localBounds = ComputeLocalBounds(gameObject.transform.position, msgObject.MeshRenderers);
    }

    public override Bounds GetLocalBounds(BoundsContext boundsContext)
    {
        return localBounds;
    }

    public override void Initialize()
    {
        base.Initialize();
        Data = MvTextMsgData.MigrateDataBasedOnVersion(Data);
        SetupCulling(msgObject.VisualObject);
        UpdateTextMessageSettings();
        msgObject.TextMesh.ForceMeshUpdate();
        InputSignalReceiver = LogicClientsideFactory.CreateStateChangeInputSignalReceiver(this, defaultInput: true, null, InputStateUpdateCallback);
        ToggleText(InputSignalReceiver.CurrentlyIsHot);
    }

    private void ToggleText(bool visible)
    {
        msgObject.TextMessageParentObject.SetActive(visible);
    }

    private void InputStateUpdateCallback(LogicInputState logicInputState, LogicObjectManager logicObjectManager)
    {
        if (logicInputState == LogicInputState.FromColdToHot)
        {
            ToggleText(visible: true);
        }
        if (logicInputState == LogicInputState.FromHotToCold)
        {
            ToggleText(visible: false);
        }
    }

    public override void InitializeInventory()
    {
        base.InitializeInventory();
        UnityEngine.Object.Destroy(msgObject.TextMesh);
        msgObject.Background.enabled = false;
    }

    public override void OnDataUpdate()
    {
        UpdateTextMessageSettings();
        LogicObjectManager.ResetChunk(Id, MVGameControllerBase.WOCM);
    }

    private void UpdateTextMessageSettings()
    {
        UpdateText();
        UpdateFontSettings();
        UpdateTextMessageBackground();
        UpdateTextObjectBillboardSettings();
        UpdateTextCulling();
    }

    private void UpdateText()
    {
        msgObject.TextMesh.text = Data.GetValueOrDefault(MvTextMsgData.Keys.TextKey, (string)MvTextMsgData.DefaultData[MvTextMsgData.Keys.TextKey]);
    }

    private void UpdateFontSettings()
    {
        msgObject.SetFontIndex(Data.GetValueOrDefault(MvTextMsgData.Keys.FontSelectionKey, (int)MvTextMsgData.DefaultData[MvTextMsgData.Keys.FontSelectionKey]));
        Material fontMaterial = msgObject.TextMesh.fontMaterial;
        float valueOrDefault = Data.GetValueOrDefault(MvTextMsgData.Keys.TextSizeKey, (float)MvTextMsgData.DefaultData[MvTextMsgData.Keys.TextSizeKey]);
        msgObject.TextMesh.fontSize = valueOrDefault * StoredFontSizeValueToTMPFontSize;
        float valueOrDefault2 = Data.GetValueOrDefault(MvTextMsgData.Keys.TextThicknessKey, (float)MvTextMsgData.DefaultData[MvTextMsgData.Keys.TextThicknessKey]);
        fontMaterial.SetFloat("_FaceDilate", valueOrDefault2);
        msgObject.TextMesh.UpdateMeshPadding();
        Color colorOrDefault = Data.GetColorOrDefault(MvTextMsgData.Keys.TextColorKey, MvTextMsgData.DefaultData.GetColorOrDefault(MvTextMsgData.Keys.TextColorKey));
        fontMaterial.SetColor("_FaceColor", colorOrDefault);
        bool valueOrDefault3 = Data.GetValueOrDefault(MvTextMsgData.Keys.TextOutlineToggleKey, (bool)MvTextMsgData.DefaultData[MvTextMsgData.Keys.TextOutlineToggleKey]);
        msgObject.SetFontHasOutline(valueOrDefault3);
        if (valueOrDefault3)
        {
            fontMaterial.EnableKeyword("OUTLINE_ON");
        }
        else
        {
            fontMaterial.DisableKeyword("OUTLINE_ON");
        }
        float valueOrDefault4 = Data.GetValueOrDefault(MvTextMsgData.Keys.TextOutlineThicknessKey, (float)MvTextMsgData.DefaultData[MvTextMsgData.Keys.TextOutlineThicknessKey]);
        fontMaterial.SetFloat("_OutlineWidth", valueOrDefault4);
        Color colorOrDefault2 = Data.GetColorOrDefault(MvTextMsgData.Keys.TextOutlineColorKey, MvTextMsgData.DefaultData.GetColorOrDefault(MvTextMsgData.Keys.TextOutlineColorKey));
        fontMaterial.SetColor("_OutlineColor", colorOrDefault2);
        bool valueOrDefault5 = Data.GetValueOrDefault(MvTextMsgData.Keys.TextItalicToggleKey, (bool)MvTextMsgData.DefaultData[MvTextMsgData.Keys.TextItalicToggleKey]);
        msgObject.SetFontStyle(valueOrDefault5, FontStyles.Italic);
        bool valueOrDefault6 = Data.GetValueOrDefault(MvTextMsgData.Keys.TextUnderscoredToggleKey, (bool)MvTextMsgData.DefaultData[MvTextMsgData.Keys.TextUnderscoredToggleKey]);
        msgObject.SetFontStyle(valueOrDefault6, FontStyles.Underline);
    }

    private void UpdateTextMessageBackground()
    {
        bool valueOrDefault = Data.GetValueOrDefault(MvTextMsgData.Keys.BackgroundToggleKey, (bool)MvTextMsgData.DefaultData[MvTextMsgData.Keys.BackgroundToggleKey]);
        msgObject.Background.gameObject.SetActive(valueOrDefault);
        float padding = Data.GetValueOrDefault(MvTextMsgData.Keys.TextSizeKey, (float)MvTextMsgData.DefaultData[MvTextMsgData.Keys.TextSizeKey]) * StoredFontSizeValueToTMPFontSize;
        float width = Data.GetValueOrDefault(MvTextMsgData.Keys.BackgroundWidthKey, (float)MvTextMsgData.DefaultData[MvTextMsgData.Keys.BackgroundWidthKey]);
        if (!valueOrDefault)
        {
            width = 9999999f;
        }
        msgObject.SetSize(width, padding);
        msgObject.Background.radius = Data.GetValueOrDefault(MvTextMsgData.Keys.BackgroundRadiusKey, (float)MvTextMsgData.DefaultData[MvTextMsgData.Keys.BackgroundRadiusKey]) / MvTextMsgData.FontSizeConversion;
        bool valueOrDefault2 = Data.GetValueOrDefault(MvTextMsgData.Keys.BackgroundOutlineToggleKey, (bool)MvTextMsgData.DefaultData[MvTextMsgData.Keys.BackgroundOutlineToggleKey]);
        float valueOrDefault3 = Data.GetValueOrDefault(MvTextMsgData.Keys.BackgroundOutlineThicknessKey, (float)MvTextMsgData.DefaultData[MvTextMsgData.Keys.BackgroundOutlineThicknessKey]);
        msgObject.Background.borderThickness = (valueOrDefault2 ? valueOrDefault3 : 0f) / MvTextMsgData.FontSizeConversion;
        msgObject.Background.color = Data.GetColorOrDefault(MvTextMsgData.Keys.BackgroundColorKey, MvTextMsgData.DefaultData.GetColorOrDefault(MvTextMsgData.Keys.BackgroundColorKey));
        msgObject.Background.borderColor = Data.GetColorOrDefault(MvTextMsgData.Keys.BackgroundOutlineColorKey, MvTextMsgData.DefaultData.GetColorOrDefault(MvTextMsgData.Keys.BackgroundOutlineColorKey));
        msgObject.Background.SetAllDirty();
    }

    private void UpdateTextObjectBillboardSettings()
    {
        msgObject.SetBillboard(Data.GetValueOrDefault(MvTextMsgData.Keys.BillboardToggleKey, (bool)MvTextMsgData.DefaultData[MvTextMsgData.Keys.BillboardToggleKey]));
    }

    private void UpdateTextCulling()
    {
        float num = msgObject.TextMesh.bounds.extents.magnitude;
        if (msgObject.Background.gameObject.activeSelf)
        {
            num = Mathf.Max(msgObject.Background.GetPixelAdjustedRect().max.magnitude, num);
        }
        cullingSubscriberBase.Radius = num;
    }
}
