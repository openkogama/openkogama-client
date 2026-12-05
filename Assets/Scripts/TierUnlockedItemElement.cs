using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public class TierUnlockedItemElement : MonoBehaviour
{
    [SerializeField]
    private InventoryItemPreviewer objectPreviewerPrefab;
    [SerializeField]
    private RawImage previewImage;
    [SerializeField]
    private int previewWidth;
    [SerializeField]
    private int previewHeight;
    [SerializeField]
    private UnityEngine.UI.Text itemAmountText;
    [SerializeField]
    private Image teamRequirementImage;
    private InventoryItemPreviewer objectPreviewer;
    private Transform rootTransform;
    private MVWorldObjectClient previewObject;
    private Vector3 cameraOffset = new Vector3(0f, 0f, 0f);
    private MVTeam team = MVTeam.None;

    public TierUnlockedItemElement() { }

    public void SetTeam(MVTeam team)
    {
        this.team = team;
        teamRequirementImage.gameObject.SetActive(value: true);
        teamRequirementImage.color = GetTeamColor(team);
    }

    public void Initialize(List<MVWorldObjectClient> tierShopItemData, int itemIndex)
    {
        objectPreviewer = Object.Instantiate(objectPreviewerPrefab);
        previewObject = tierShopItemData[0];
        if (InventoryItem.localItemDescriptionOverride.ContainsKey(previewObject.DocumentationType))
        {
            cameraOffset = InventoryItem.localItemDescriptionOverride[previewObject.DocumentationType].CameraPreviewerOffset;
        }
        GameObject gameObject = CreatePreviewObjectClone();
        gameObject.transform.localRotation = Quaternion.identity;
        rootTransform = new GameObject("Preview Root - TierShopItem").transform;
        Vector3 previewPosition = new Vector3(300f, 300f, 10f * (float)itemIndex);
        objectPreviewer.Initialize(previewWidth, previewHeight, CameraClearFlags.Color, previewObject.PreviewLayerMask, cameraOffset, rootTransform, previewPosition, previewObject.WorldObjectType.ToString(), previewObject, gameObject);
        previewImage.texture = objectPreviewer.PreviewTexture;
        itemAmountText.text = "x" + tierShopItemData.Count;
    }

    private GameObject CreatePreviewObjectClone() { return default; }

    private Color GetTeamColor(MVTeam team)
    {
        return team switch
        {
            MVTeam.Red => Styles.GetColor(ColorStyle.TeamRed), 
            MVTeam.Blue => Styles.GetColor(ColorStyle.TeamBlue), 
            MVTeam.Green => Styles.GetColor(ColorStyle.TeamGreen), 
            MVTeam.Yellow => Styles.GetColor(ColorStyle.TeamYellow), 
            MVTeam.None => Styles.GetColor(ColorStyle.OffWhite), 
            _ => Styles.GetColor(ColorStyle.OffWhite), 
        };
    }

    private void OnDestroy()
    {
        if (rootTransform != null)
        {
            Object.Destroy(rootTransform.gameObject);
        }
        rootTransform = null;
        previewObject.UnSetupTierInventory();
    }
}
