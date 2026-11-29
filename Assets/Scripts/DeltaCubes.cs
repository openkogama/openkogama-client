using System;
using System.Collections.Generic;
using MV.WorldObject;

public class DeltaCubes
{
    private readonly Queue<KeyValuePair<IntVector, CubeAction>> cubeChange;

    public Queue<KeyValuePair<IntVector, CubeAction>> CubeChange { get => default; }
    public int Count { get => default; }

    public DeltaCubes() { }
    public DeltaCubes(IEnumerable<KeyValuePair<IntVector, CubeAction>> cubeChangeOriginal) { }

    public void Clear() { }
    public void Enqueue(IntVector iVector, CubeAction cubeAction) { }
    public byte[] Dequeue(RuntimePrototypeCubeModel rpcm) { return default; }
}
