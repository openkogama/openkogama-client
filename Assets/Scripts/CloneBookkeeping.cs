using System;
using System.Collections.Generic;

public class CloneBookkeeping
{
    public int cloneIdIncrement;
    public int cloneLinkIdIncrement;
    public int cloneObjectLinkIdIncrement;
    public List<int> linkIds;
    public List<int> objectLinkIds;
    public Dictionary<int, int> worldObjectIdsMaps;

    public CloneBookkeeping() { }
}
