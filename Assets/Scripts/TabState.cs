using System;

public class TabState
{
    private readonly int slotsPrPage;
    public readonly string name;
    public int highestSlotIndex;
    public int currentPage;

    public int MaxPages { get => default; }
    public int[] SlotRange { get => default; }
    public int TabID { get; private set; }

    public TabState(int tabId, string name, int slotsPrPage) { }

    public bool UpdatePage(int pageDir) { return default; }
    public bool SetPage(int page) { return default; }
    public bool SlotIndexIsInRange(int slotIndex) { return default; }
}
