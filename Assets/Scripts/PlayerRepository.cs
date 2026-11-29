using System;
using System.Collections.Generic;
using MV.WorldObject;

public class PlayerRepository : ARepository
{
    private Dictionary<int, MVItem> playerInventory;

    public IDictionary<int, MVItem> PlayerInventory { get => default; }

    public PlayerRepository() { }

    public override void RemoveItem(int itemId) { }
    public Dictionary<int, MVItem> GetItemsByItemCategory(int[] itemCategories) { return default; }
    public int CountItemsWithOriginalID(int originalId) { return default; }
    public void CreateWorldObjectHierarchies() { }
}
