using System;
using System.Collections.Generic;

public class TimeoutMap
{
    private readonly float timeOut;
    private Dictionary<int, float> weaponTimeOutMap;
    private HashSet<int> removeSet;

    public TimeoutMap(float timeOut) { }

    public void Update() { }
    public void Add(int id) { }
    public bool Contains(int id) { return default; }
}
