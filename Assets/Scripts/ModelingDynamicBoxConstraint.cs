using System;
using MV.WorldObject;
using UnityEngine;

public class ModelingDynamicBoxConstraint : ModelingBoxConstraint
{
    private MVCubeModelBase cubeModel;

    public ObscuredIntVector Size { get; private set; }

    public ModelingDynamicBoxConstraint(MVCubeModelBase cubeModel, IntVector constraintSize) : base(default(IntVector)) { }

    public void DetachFromCubeModel() { }
    public override bool CanAddCubeAt(IntVector pos) { return default; }
    public override bool CanRemoveCubeAt(IntVector pos) { return default; }
    public override bool CanEditCubeAt(IntVector pos) { return default; }
    private void CubeModel_Changed(CubeModelChangedEventArgs e) { }
    private Vector3 CalcConstraintBoxCenter(MVCubeModelBase model) { return default; }
}
