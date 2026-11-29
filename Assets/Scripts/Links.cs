using System;
using System.Collections.Generic;
using MV.WorldObject;

public class Links
{
    private readonly Dictionary<int, Link> links;
    private readonly Dictionary<int, LinkObjectScript> linkObjects;

    public Links() { }

    public bool RemoveLink(int linkID, MVWorldObjectClient outputWo, MVWorldObjectClient inputWo) { return default; }
    public void Update() { }
    public bool Contains(int linkID) { return default; }
    public Link GetLink(int linkID) { return default; }
    public void AddLink(Link link, MVWorldObjectClient outputWo, MVWorldObjectClient inputWo) { }
}
