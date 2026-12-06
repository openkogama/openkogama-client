using System;
using MV.WorldObject;

namespace UGUI.Desktop.Scripts.EditMode.FirstTimeSystem
{
    public class WorldObjectTypeInShopChecker
    {
        private bool haveCheckedItemAvailability;
        private bool itemAvailable;

        public WorldObjectTypeInShopChecker() { }

        public bool IsItemInShop(WorldObjectType worldObjectType)
        {
            if (!haveCheckedItemAvailability)
            {
                itemAvailable = MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository.HasShopWorldObjectType(worldObjectType);
                haveCheckedItemAvailability = true;
            }
            return itemAvailable;
        }
    }
}
