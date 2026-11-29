using System;
using UnityEngine.Scripting;

public class BadgeUrlData
{
    private int level;
    private string url;
    private int friendsLimit;

    [Preserve]
    public int Level { get => default; set { } }
    [Preserve]
    public string URL { get => default; set { } }
    [Preserve]
    public int FriendsLimit { get => default; set { } }

    [Preserve]
    public BadgeUrlData() { }
    public BadgeUrlData(int level, string url) { }

    public override string ToString() { return default; }
}
