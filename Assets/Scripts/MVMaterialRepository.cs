using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using MV.WorldObject.Subscription;
using UnityEngine;

public class MVMaterialRepository
{
    public const int DEFAULT_MATERIAL_ID = 21;
    private static MVMaterialRepository instance;
    public bool allowDestructibleMaterialSelection;
    private readonly List<MVMaterial> materials = new List<MVMaterial>();
    private readonly MVMaterial noMaterial;
    private readonly MVMaterial inAirMaterial = new MVMaterial();
    private readonly PhysicalProperties physicalPropertiesDefault = new PhysicalProperties(0.43f, 0f, 1f, 20f, 0f);

    public static bool AllowDestructibleMaterialSelection
    {
        get
        {
            return instance.allowDestructibleMaterialSelection;
        }
        set
        {
            instance.allowDestructibleMaterialSelection = value;
        }
    }

    public int MaterialCount => materials.Count;
    public MVMaterial InAirMaterial => inAirMaterial;
    public bool IsButtonTexturesInitialized { get; private set; }

    public MVMaterialRepository()
    {
        instance = this;
        noMaterial = new MVMaterial(24, MaterialDescription.materialDescriptions[24].Name, MaterialDescription.materialDescriptions[24].Description, physicalPropertiesDefault, MaterialSound.None, AvatarModifierPackageType.None, 0, isUnlocked: false, null);
        inAirMaterial = new MVMaterial(MVPhysics.airPhysicalProperties, MaterialSound.None, AvatarModifierPackageType.None);
    }

    public void InitializeMaterials(Dictionary<object, object> materialList)
    {
        bool flag = MVGameControllerBase.Game.LocalPlayer.SubscriptionRules.HasBenefit(SubscriptionBenefit.FreeBuildingMaterials);
        foreach (byte key in materialList.Keys)
        {
            Dictionary<object, object> dictionary = (Dictionary<object, object>)materialList[key];
            string name = dictionary[(byte)DBQueryKeys.MaterialName] as string;
            string description = dictionary[(byte)DBQueryKeys.MaterialDescription] as string;
            string path = dictionary[(byte)DBQueryKeys.MaterialPath] as string;
            MaterialSound materialSound = (MaterialSound)dictionary[(byte)DBQueryKeys.MaterialSound];
            AvatarModifierPackageType modifierPackageType = (AvatarModifierPackageType)dictionary[(byte)DBQueryKeys.AvatarModifierPackageType];
            int priceGold = (int)dictionary[(byte)DBQueryKeys.MaterialUnlockPrice];
            bool isUnlocked = flag || (bool)dictionary[(byte)DBQueryKeys.MaterialUnlocked];
            float[] physicalProperties = (float[])dictionary[(byte)DBQueryKeys.MaterialPhysicalProperties];
            AddMaterial(name, description, path, materialSound, modifierPackageType, priceGold, isUnlocked, physicalProperties, null);
        }
        MVMaterial material = GetMaterial(DEFAULT_MATERIAL_ID);
        if (material.IsDestructible || !material.isUnlocked)
        {
            throw new Exception("Default material is invalid");
        }
        GenerateMaterialButtonTextures();
    }

    public void Reset()
    {
        instance = null;
    }

    public void SetMaterialPrice(int materialID, int materialUnlockPriceGold)
    {
        materials[materialID].unlockPriceGold = materialUnlockPriceGold;
    }

    public void SetMaterialUnlocked(int materialId, bool unlocked)
    {
        materials[materialId].isUnlocked = unlocked;
    }

    private bool AllMaterialUnlocked()
    {
        int num = 0;
        foreach (MVMaterial material in materials)
        {
            if (material.isUnlocked)
            {
                num++;
            }
        }
        if (materials.Count == num)
        {
            return true;
        }
        return false;
    }

    public void GenerateMaterialButtonTextures()
    {
        MaterialButtonTextureGenerator materialButtonTextureGenerator = UnityEngine.Object.Instantiate(PrefabPool.Instance.MaterialButtonTextureGenerator);
        foreach (MVMaterial material in materials)
        {
            material.RegenerateButtonTexture(materialButtonTextureGenerator);
        }
        UnityEngine.Object.Destroy(materialButtonTextureGenerator.gameObject);
        IsButtonTexturesInitialized = true;
    }

    public void AddMaterial(string name, string description, string path, MaterialSound materialSound, AvatarModifierPackageType modifierPackageType, int priceGold, bool isUnlocked, float[] physicalProperties, MaterialButtonTextureGenerator materialButtonTextureGenerator)
    {
        materials.Add(new MVMaterial(materials.Count, name, description, new PhysicalProperties(physicalProperties[0], physicalProperties[1], physicalProperties[2], physicalProperties[3], physicalProperties[4]), materialSound, modifierPackageType, priceGold, isUnlocked, materialButtonTextureGenerator));
    }

    public MVMaterial GetMaterial(byte materialId)
    {
        if (materialId >= materials.Count)
        {
            return noMaterial;
        }
        return materials[materialId];
    }

    public PhysicalProperties GetMaterialPhysicalProperties(byte materialId)
    {
        if (materialId >= materials.Count)
        {
            return noMaterial.PhysicalProperties;
        }
        return materials[materialId].PhysicalProperties;
    }

    public bool IsMaterialUnlocked(byte[] mats)
    {
        foreach (byte mat in mats)
        {
            if (!IsMaterialUnlocked(mat))
            {
                return false;
            }
        }
        return true;
    }

    public bool IsMaterialUnlocked(byte mat)
    {
        return GetMaterial(mat).isUnlocked;
    }
}
