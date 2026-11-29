using System;
using System.Collections.Generic;
using UnityEngine;

public class GreyOutObjectScript : MonoBehaviour
{
    public GameObject pickupObject;
    private Shader cubeModelHiddenShader;
    private Shader standardHiddenShader;
    private List<PickupOriginalMaterials> pickupOriginalMaterials;
    private bool isGreyedIn;

    public bool IsGreyedIn { get => default; }

    private class PickupOriginalMaterials
    {
        public MeshRenderer meshRenderer;
        public Material[] originalMaterials;
        public bool meshRendererEnabled;

        public PickupOriginalMaterials(MeshRenderer meshRenderer) { }

        public override string ToString() { return default; }
    }

    public GreyOutObjectScript() { }

    private void Awake() { }
    public void SetPickupObject(GameObject pickupObject) { }
    public void Hide() { }
    public void GreyIn() { }
    public void GreyOut() { }
    public void InitializeOriginalMaterials() { }
    private static void GreyInExec(PickupOriginalMaterials pickupOriginalMaterial) { }
    private void GreyOutExec(PickupOriginalMaterials pickupOriginalMaterial) { }
    private void HideExec(PickupOriginalMaterials pickupOriginalMaterial) { }
    private void ExecuteOnMaterials(Action<PickupOriginalMaterials> action) { }
}
