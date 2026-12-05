using System;

public struct Cell
{
    public Cube cube;
    public byte lightValue;

    public Cell(Cube cube) : this() { }

    public Cell Clone()
    {
        return new Cell(Cube.Clone(cube));
    }
}
