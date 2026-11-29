using System;
using System.Collections.Generic;

public class AvatarRepositoryItem
{
    public byte[] data;
    public int priceGold;
    public int slotPosition;
    public string name;
    public int itemID;

    public AvatarRepositoryItem(Dictionary<object, object> outData, int key) { }
}
