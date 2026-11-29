using System;
using System.Collections.Generic;

public class AvatarRepository
{
    private readonly Dictionary<int, AvatarRepositoryItem> avatars;

    public int Count { get => default; }

    public AvatarRepository() { }

    public void AddItem(AvatarRepositoryItem item) { }
    public AvatarRepositoryItem GetAvatar(int slotPosition) { return default; }
    public List<AvatarRepositoryItem> GetAvatars() { return default; }
}
