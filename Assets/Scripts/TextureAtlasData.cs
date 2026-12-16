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
    public static readonly Vector2[] MeshUVs;
    public static readonly Vector2[] CubeUVs;
    private static Dictionary<Tile, MaterialData> materialDataDictionary;

    private class MaterialData
    {
        public Color colorData;
        public Vector4 emissiveData;
        public Vector4 animationData;

        public MaterialData(Color colorData, Vector4 emissiveData, Vector4 animationData) { }
    }

    static TextureAtlasData() { }

    public static void Initialize() { }
    private static void InitializeEmissiveData() { }
    private static void InitializeAnimationData() { }
    public static Color GetMaterialColorData(int materialID) { return default; }
    public static Vector4[] GetTileEmissionArray() { return default; }
    public static Vector4[] GetTileAnimationArray() { return default; }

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

    public static void StreamAtlasDataToMaterial(in Material material, bool usingSM3) { }
    public static void StreamAtlasUVsToMaterial(in Material material) { }
}
