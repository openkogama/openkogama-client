using System;

public struct Cell
{
    public Cube cube;
    public byte lightValue;

    public Cell(Cube cube)
    {
        this.cube = cube;
        lightValue = (byte)(((cube.UnIndentedSides & 0x3F) != 63) ? 1 : 0);
    }

    public Cell Clone()
    {
        return new Cell(Cube.Clone(cube));
    }
}
