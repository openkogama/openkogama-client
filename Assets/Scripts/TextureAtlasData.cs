using System;
using System.Collections.Generic;
using UnityEngine;

public static class TextureAtlasData
{
    public const int NrOfTiles = 69;
    public const int DefaultNrOfColumns = 16;
    public const int TileMarginSizeInTiles = 3;
    private const int AnimationScrollVertical = 0;
    private const int AnimationScrollHorizontal = 1;
    private const int AnimationExpandAndContract = 2;
    private const int AnimationLiquid = 3;
    private const int EmissionSolid = 0;
    private const int EmissionWave = 1;
    private const int EmissionOscillate = 2;
    private const int EmissionNoise = 3;

    public static readonly Vector2[] MeshUVs = new Vector2[4]
    {
        new Vector2(0f, 0f),
        new Vector2(1f, 0f),
        new Vector2(1f, 1f),
        new Vector2(0f, 1f)
    };

    public static readonly Vector2[] CubeUVs = new Vector2[4]
    {
        new Vector2(0f, 0f),
        new Vector2(1f, 0f),
        new Vector2(0f, 1f),
        new Vector2(1f, 1f)
    };

    private static Dictionary<Tile, MaterialData> materialDataDictionary;

    private class MaterialData
    {
        public Color colorData;
        public Vector4 emissiveData;
        public Vector4 animationData;

        public MaterialData(Color colorData, Vector4 emissiveData, Vector4 animationData)
        {
            this.colorData = colorData;
            this.emissiveData = emissiveData;
            this.animationData = animationData;
        }
    }

    public static void Initialize()
    {
        materialDataDictionary = new Dictionary<Tile, MaterialData>();
        for (int i = 0; i < NrOfTiles; i++)
        {
            materialDataDictionary.Add((Tile)i, new MaterialData(new Color(i, 0f, 0f, 0f), Vector4.zero, Vector4.zero));
        }
        InitializeEmissiveData();
        InitializeAnimationData();
    }

    private static void InitializeEmissiveData()
    {
        materialDataDictionary[Tile.funcLava00].emissiveData.x = 0.75f;
        materialDataDictionary[Tile.funcLava01].emissiveData.x = 0.7f;
        materialDataDictionary[Tile.Kill].emissiveData.x = 0.4f;
        materialDataDictionary[Tile.grid00].emissiveData.x = 1f;
        materialDataDictionary[Tile.grid01].emissiveData.x = 1f;
        materialDataDictionary[Tile.cloud00].emissiveData.x = 0.9f;
        materialDataDictionary[Tile.circuit00].emissiveData.x = 0.5f;
        materialDataDictionary[Tile.funcLava00].emissiveData.y = 1f;
        materialDataDictionary[Tile.circuit00].emissiveData.y = 0.75f;
        materialDataDictionary[Tile.funcLava00].emissiveData.z = 0.4f;
        materialDataDictionary[Tile.funcLava01].emissiveData.z = 0.2f;
        materialDataDictionary[Tile.Kill].emissiveData.z = 0.2f;
        materialDataDictionary[Tile.Heal].emissiveData.z = 0.5f;
        materialDataDictionary[Tile.Speed].emissiveData.z = 0.5f;
        materialDataDictionary[Tile.circuit00].emissiveData.z = 0.3f;
        materialDataDictionary[Tile.funcLava00].emissiveData.w = 0.5f;
        materialDataDictionary[Tile.funcLava01].emissiveData.w = 0.2f;
        materialDataDictionary[Tile.Kill].emissiveData.w = 0.2f;
        materialDataDictionary[Tile.circuit00].emissiveData.w = 0.3f;
    }

    private static void InitializeAnimationData()
    {
        materialDataDictionary[Tile.Scrolling].animationData.x = 1f;
        materialDataDictionary[Tile.Speed].animationData.x = 1f;
        materialDataDictionary[Tile.funcBouncy00].animationData.z = 1f;
        materialDataDictionary[Tile.funcBouncy02].animationData.z = 1f;
        materialDataDictionary[Tile.funcLava00].animationData.w = 0.05f;
        materialDataDictionary[Tile.funcSlime00].animationData.w = 0.1f;
        materialDataDictionary[Tile.funcLava01].animationData.w = 1f;
        materialDataDictionary[Tile.Kill].animationData.w = 1f;
    }

    public static Color GetMaterialColorData(int materialID)
    {
        return materialDataDictionary[(Tile)materialID].colorData;
    }

    public static Vector4[] GetTileEmissionArray()
    {
        Vector4[] array = new Vector4[NrOfTiles];
        for (int i = 0; i < NrOfTiles; i++)
        {
            array[i] = materialDataDictionary[(Tile)i].emissiveData;
        }
        return array;
    }

    public static Vector4[] GetTileAnimationArray()
    {
        Vector4[] array = new Vector4[NrOfTiles];
        for (int i = 0; i < NrOfTiles; i++)
        {
            array[i] = materialDataDictionary[(Tile)i].animationData;
        }
        return array;
    }

    private static ValueTuple<int, int> TileSizeAndMargin(int atlasWidth)
    {
        int num = atlasWidth / 16;
        return new ValueTuple<int, int>(num, (int)((float)num * 0.115384616f));
    }

    public static int AtlasColumns(int atlasWidth)
    {
        ValueTuple<int, int> valueTuple = TileSizeAndMargin(atlasWidth);
        return atlasWidth / (valueTuple.Item1 + valueTuple.Item2 * 2);
    }

    public static Vector4 TileUVData(int atlasWidth, int atlasHeight)
    {
        ValueTuple<int, int> valueTuple = TileSizeAndMargin(atlasWidth);
        int item = valueTuple.Item1;
        int item2 = valueTuple.Item2;
        return new Vector4((float)item / (float)atlasWidth, (float)item / (float)atlasHeight, (float)item2 / (float)atlasWidth, (float)item2 / (float)atlasHeight);
    }

    public static void StreamAtlasDataToMaterial(in Material material, bool usingSM3)
    {
        if (!usingSM3)
        {
            StreamAtlasUVsToMaterial(in material);
        }
        material.SetVectorArray("_EmissionData", GetTileEmissionArray());
        material.SetVectorArray("_AnimationData", GetTileAnimationArray());
    }

    public static void StreamAtlasUVsToMaterial(in Material material)
    {
        int width = material.mainTexture.width;
        int height = material.mainTexture.height;
        if (TileSizeAndMargin(width).Item2 == 0)
        {
            int size = width / 16;
            material.SetVector("_TileUVData", new Vector4((float)size / width, (float)size / height, 0.5f / width, 0.5f / height));
            material.SetInt("_AtlasColumns", width / (size + 1));
            return;
        }
        material.SetVector("_TileUVData", TileUVData(width, height));
        material.SetInt("_AtlasColumns", AtlasColumns(width));
    }
}
