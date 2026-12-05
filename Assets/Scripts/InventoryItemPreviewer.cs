using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class InventoryItemPreviewer : MonoBehaviour
{
    private const float PreviewObjMaxSize = 2f;
    private const float PreviewItemRotateSpeed = 9.3f;
    private Vector3 previewCamOffset = Vector3.zero;
    private Vector3 inventoryItemStandardOffset = new Vector3(4.57f, 2f, 0.15f);
    private LayerFlags layersToRender;
    [SerializeField]
    public Camera previewCam;
    private RenderTexture previewTexture;
    private Vector3 pivotPoint;
    private readonly Dictionary<MVWorldObjectDocumentationType, float> WorldObjectCameraFOVOverload = new Dictionary<MVWorldObjectDocumentationType, float> { 
    {
        MVWorldObjectDocumentationType.HamsterBall,
        50f
    } };

    public RenderTexture PreviewTexture => previewTexture;
    public GameObject PreviewGameObject { get; private set; }

    public InventoryItemPreviewer() { }

    public void Initialize(int textureWidth, int textureHeight, CameraClearFlags clearFlags, LayerFlags layersToRender, Vector3 cameraOffset, Transform previewItemsRoot, Vector3 previewPosition, string name, MVWorldObjectClient wo, GameObject woGameObjectCopy) { }

    private void OnPreCull()
    {
        LayerUtil.SetLayerRecursively(PreviewGameObject.transform, (int)layersToRender, LayerMask.NameToLayer("Preview"));
    }

    private void OnPostRender()
    {
        LayerUtil.SetLayerRecursively(PreviewGameObject.transform, "Preview", "Hidden");
    }

    public void UpdateRotation(float rotateSpeed = 0f) { }

    private void OnDestroy()
    {
        if (previewCam != null)
        {
            previewCam.targetTexture = null;
        }
        if (previewTexture != null)
        {
            previewTexture.DiscardContents();
            RenderTexture.ReleaseTemporary(previewTexture);
            previewTexture = null;
        }
        Object.Destroy(gameObject);
    }
}
