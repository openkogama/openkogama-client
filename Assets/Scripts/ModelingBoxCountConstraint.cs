using System;
using MV.WorldObject;

public class ModelingBoxCountConstraint : ModelingBoxConstraint
{
    private MVCubeModelBase cubeModel;
    private int minCubesCount;

    public ModelingBoxCountConstraint(MVCubeModelBase cubeModel, IntVector minCorner, IntVector maxCorner, int minCubeCount) : base(default(IntVector)) { }

    public override bool CanAddCubeAt(IntVector pos) { return default; }
    public override bool CanRemoveCubeAt(IntVector pos) { return default; }
    public override bool CanEditCubeAt(IntVector pos) { return default; }
    private void CubeModel_Changed(object sender, CubeModelChangedEventArgs e) { }
}
