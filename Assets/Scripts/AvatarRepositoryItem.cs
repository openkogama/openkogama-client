using System;
using System.Collections.Generic;
using MV.Common;

public class AvatarRepositoryItem
{
    public byte[] data;
    public int priceGold;
    public int slotPosition;
    public string name;
    public int itemID;

    public AvatarRepositoryItem(Dictionary<object, object> outData, int key)
    {
        data = (byte[])((Dictionary<object, object>)outData[key])[(byte)DBQueryKeys.KogamaData];
        itemID = key;
        name = "Avatar " + key;
        priceGold = (int)((Dictionary<object, object>)outData[key])[(byte)DBQueryKeys.PriceGold];
        slotPosition = (int)((Dictionary<object, object>)outData[key])[(byte)DBQueryKeys.PositionIndex];
    }
}
