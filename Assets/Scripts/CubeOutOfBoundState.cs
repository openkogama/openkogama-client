using System;

public enum CubeOutOfBoundState
{
    WithinBounds = 0,
    OutOfBoundsAdd = 1,
    OutOfBoundsRemove = 2,
    NoChange = 3,
    OutOfBoundsAddEdge = 4,
    OutOfBoundsAddVertex = 5
}
