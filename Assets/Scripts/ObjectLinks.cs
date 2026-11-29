using System;
using System.Collections.Generic;
using MV.WorldObject;

public class ObjectLinks
{
    protected readonly Dictionary<int, ObjectLink> objectLinks;
    protected readonly Dictionary<int, ObjectLinkObjectScript> objectLinkObjects;

    public ObjectLinks() { }

    public ObjectLink GetObjectLink(int objectLinkID) { return default; }
    public void Update() { }
    public bool Contains(int objectLinkID) { return default; }
    public bool RemoveObjectLink(ObjectLink link, MVWorldObjectClient objectConnectorWo, MVWorldObjectClient objectWo) { return default; }
    public bool AddObjectLink(ObjectLink objectLink, MVWorldObjectClient objectConnectorWo, MVWorldObjectClient objectWo) { return default; }
}
