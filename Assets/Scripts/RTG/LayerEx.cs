using System;
using System.Collections.Generic;

namespace RTG
{
    public static class LayerEx
    {
        public static int GetMinLayer() { return default; }
        public static int GetMaxLayer() { return default; }
        public static bool IsLayerBitSet(int layerBits, int layerNumber) { return default; }
        public static int SetLayerBit(int layerBits, int layerNumber) { return default; }
        public static int ClearLayerBit(int layerBits, int layerNumber) { return default; }
        public static bool IsLayerValid(int layerNumber) { return default; }
        public static List<string> GetAllLayerNames() { return default; }
    }
}
