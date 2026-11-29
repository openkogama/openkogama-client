using System;
using System.Collections.Generic;
using MV.WorldObject;

public class MVMaterialRepository
{
    public const int DEFAULT_MATERIAL_ID = 21;
    private static MVMaterialRepository instance;
    public bool allowDestructibleMaterialSelection;
    private readonly List<MVMaterial> materials;
    private readonly MVMaterial noMaterial;
    private readonly MVMaterial inAirMaterial;
    private readonly PhysicalProperties physicalPropertiesDefault;

    public static bool AllowDestructibleMaterialSelection { get => default; set { } }
    public int MaterialCount { get => default; }
    public MVMaterial InAirMaterial { get => default; }
    public bool IsButtonTexturesInitialized { get; private set; }

    public MVMaterialRepository() { }

    public void InitializeMaterials(Dictionary<object, object> materialList) { }
    public void Reset() { }
    public void SetMaterialPrice(int materialID, int materialUnlockPriceGold) { }
    public void SetMaterialUnlocked(int materialId, bool unlocked) { }
    private bool AllMaterialUnlocked() { return default; }
    public void GenerateMaterialButtonTextures() { }
    public void AddMaterial(string name, string description, string path, MaterialSound materialSound, AvatarModifierPackageType modifierPackageType, int priceGold, bool isUnlocked, float[] physicalProperties, MaterialButtonTextureGenerator materialButtonTextureGenerator) { }
    public MVMaterial GetMaterial(byte materialId) { return default; }
    public PhysicalProperties GetMaterialPhysicalProperties(byte materialId) { return default; }
    public bool IsMaterialUnlocked(byte[] mats) { return default; }
    public bool IsMaterialUnlocked(byte mat) { return default; }
}
