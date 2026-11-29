using System;
using System.Collections.Generic;

public class ItemCategories
{
    private Dictionary<string, int> itemCategoriesNameID;
    private Dictionary<int, string> itemCategoriesIDName;

    public ItemCategories(Dictionary<string, int> itemCategories) { }

    public int NameToID(string name) { return default; }
    public string IDToName(int id) { return default; }
    public string[] GetNames() { return default; }
}
