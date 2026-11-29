using System;
using MV.WorldObject;

public class LogicObjectManagerClient : LogicObjectManager
{
    public LogicObjectManagerClient(int timeStamp, bool trackLoops) { }

    public int OnLinkAdded(Link link, IWorldObjectManager worldObjectManager) { return default; }
    public int OnLinkRemoved(Link link, IWorldObjectManager worldObjectManager) { return default; }
    public void Clear() { }
}
