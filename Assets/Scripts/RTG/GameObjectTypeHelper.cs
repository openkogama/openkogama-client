using System;
using System.Collections.Generic;

namespace RTG
{
    public static class GameObjectTypeHelper
    {
        private static int _numTypes;
        private static List<GameObjectType> _allObjectTypes;
        private static GameObjectType _allCombined = (GameObjectType)127;

        public static int NumTypes => _numTypes;
        public static GameObjectType[] AllObjectTypes { get => default; }
        public static GameObjectType AllCombined => _allCombined;

        static GameObjectTypeHelper() { }

        public static bool Is3DObjectType(GameObjectType objectType) { return default; }
        public static bool Is2DObjectType(GameObjectType objectType) { return default; }
        public static bool HasVolume(GameObjectType objectType) { return default; }
        public static bool IsTypeBitSet(int objectTypeMask, GameObjectType typeBit) { return default; }
        public static int SetTypeBit(int objectTypeMask, GameObjectType typeBit) { return default; }
        public static int ClearTypeBit(int objectTypeMask, GameObjectType typeBit) { return default; }
    }
}
