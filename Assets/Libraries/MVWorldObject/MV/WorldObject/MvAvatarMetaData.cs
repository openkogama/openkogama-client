using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject
{
    public class MvAvatarMetaData
    {
        public readonly int avatarID = -1;
        public readonly string name = "";
        public readonly int priceGold = -1;
        public readonly bool isOnMarketPlace;
        public readonly bool canBeSoldOnMarketPlace;

        public MvAvatarMetaData(BytePacker bp)
        {
            avatarID = bp.ReadInt32();
            name = bp.ReadString();
            priceGold = bp.ReadInt32();
            isOnMarketPlace = bp.ReadBoolean();
            canBeSoldOnMarketPlace = bp.ReadBoolean();
        }

        public override string ToString()
        {
            return $"avatarID: {avatarID}. name: {name}. priceGold: {priceGold}. isOnMarketPlace: {isOnMarketPlace}. canBeSoldOnMarketPlace: {canBeSoldOnMarketPlace}.";
        }
    }
}
