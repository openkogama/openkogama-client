using System;
using MV.WorldObject;

public class ChunkInstancesChanged : EventArgs
{
    public readonly ChangeType changeType;
    public readonly IntVector chunkPos;

    public enum ChangeType
    {
        Added = 0,
        Removed = 1,
        Clear = 2,
        Transparent = 3,
        NotTransparent = 4
    }

    public ChunkInstancesChanged(ChangeType changeType, IntVector chunkPos)
    {
        this.changeType = changeType;
        this.chunkPos = chunkPos;
    }
}
