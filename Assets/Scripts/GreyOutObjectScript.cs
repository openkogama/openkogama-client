using System;
using System.Collections.Generic;
using UnityEngine;

public class GreyOutObjectScript : MonoBehaviour
{
    public GameObject pickupObject;
    private Shader cubeModelHiddenShader;
    private Shader standardHiddenShader;
    private List<PickupOriginalMaterials> pickupOriginalMaterials = new List<PickupOriginalMaterials>();
    private bool isGreyedIn = true;

    public bool IsGreyedIn => isGreyedIn;

    private class PickupOriginalMaterials
    {
        public MeshRenderer meshRenderer;
        public Material[] originalMaterials;
        public bool meshRendererEnabled = true;

        public PickupOriginalMaterials(MeshRenderer meshRenderer)
        {
            this.meshRenderer = meshRenderer;
            originalMaterials = meshRenderer.sharedMaterials;
        }

        public override string ToString()
        {
            string empty = string.Empty;
            empty += $"GameObject: {meshRenderer.gameObject.name}.";
            empty += $"meshRenderer.enabled: {meshRenderer.enabled}.";
            return empty + $"meshRendererEnabled: {meshRendererEnabled}.";
        }
    }

    public GreyOutObjectScript() { }

    private void Awake()
    {
        enabled = false;
        if ((bool)pickupObject)
        {
            InitializeOriginalMaterials();
        }
        cubeModelHiddenShader = MVGameControllerBase.MaterialLoader.GetCubeModelUnavailableShader();
        standardHiddenShader = MVGameControllerBase.MaterialLoader.StandardItemUnavailableShader;
    }

    public void SetPickupObject(GameObject pickupObject)
    {
        this.pickupObject = pickupObject;
        InitializeOriginalMaterials();
    }

    public void Hide()
    {
        ExecuteOnMaterials(HideExec);
    }

    public void GreyIn()
    {
        ExecuteOnMaterials(GreyInExec);
        isGreyedIn = true;
    }

    public void GreyOut()
    {
        ExecuteOnMaterials(GreyOutExec);
        isGreyedIn = false;
    }

    public void InitializeOriginalMaterials()
    {
        pickupOriginalMaterials.Clear();
        MeshRenderer[] componentsInChildren = pickupObject.GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer meshRenderer in componentsInChildren)
        {
            PickupOriginalMaterials item = new PickupOriginalMaterials(meshRenderer);
            pickupOriginalMaterials.Add(item);
        }
    }

    private static void GreyInExec(PickupOriginalMaterials pickupOriginalMaterial)
    {
        pickupOriginalMaterial.meshRenderer.sharedMaterials = pickupOriginalMaterial.originalMaterials;
        pickupOriginalMaterial.meshRenderer.enabled = pickupOriginalMaterial.meshRendererEnabled;
    }

    private void GreyOutExec(PickupOriginalMaterials pickupOriginalMaterial)
    {
        foreach (Material material in pickupOriginalMaterial.meshRenderer.materials)
        {
            material.shader = material.shader.name.Contains("CubeModel") ? cubeModelHiddenShader : standardHiddenShader;
        }
    }

    private void HideExec(PickupOriginalMaterials pickupOriginalMaterial)
    {
        pickupOriginalMaterial.meshRendererEnabled = pickupOriginalMaterial.meshRenderer.enabled;
        pickupOriginalMaterial.meshRenderer.enabled = false;
    }

    private void ExecuteOnMaterials(Action<PickupOriginalMaterials> action)
    {
        for (int num = pickupOriginalMaterials.Count - 1; num >= 0; num--)
        {
            if (pickupOriginalMaterials[num].meshRenderer == null || pickupOriginalMaterials[num].meshRenderer.gameObject == null)
            {
                pickupOriginalMaterials.RemoveAt(num);
            }
            else
            {
                action(pickupOriginalMaterials[num]);
            }
        }
    }
}
