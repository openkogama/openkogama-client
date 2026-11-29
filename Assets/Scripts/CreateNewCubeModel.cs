using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class CreateNewCubeModel : MonoBehaviour
{
    [SerializeField]
    private CubeModelPopup cubeModelPopupPrefab;
    private byte currentByteMaterial;

    public CreateNewCubeModel() { }

    public void UpdateButtonTextures(byte materialId) { }
    public void OnAddCubeModelPressed() { }
}
