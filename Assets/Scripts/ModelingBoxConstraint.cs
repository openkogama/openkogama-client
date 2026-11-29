using System;
using MV.WorldObject;
using UnityEngine;

public class ModelingBoxConstraint : IModelingConstraint
{
    private ObscuredIntVector minCorner;
    private ObscuredIntVector maxCorner;
    private Vector3 center;

    public ObscuredIntVector MinCorner { get => default; protected set { } }
    public ObscuredIntVector MaxCorner { get => default; protected set { } }
    public Vector3 FMinCorner { get; private set; }
    public Vector3 FMaxCorner { get; private set; }
    public Vector3 Center { get => default; protected set { } }

    public event EventHandler<ConstraintBoxChangedEventArgs> BoxChanged;

    public ModelingBoxConstraint(IntVector size) { }
    public ModelingBoxConstraint(IntVector minCorner, IntVector maxCorner) { }

    protected void ChangeBox(IntVector minCorner, IntVector maxCorner) { }
    protected virtual void OnBoxChanged(ConstraintBoxChangedEventArgs args) { }
    public virtual bool CanAddCubeAt(IntVector pos) { return default; }
    public virtual bool CanRemoveCubeAt(IntVector pos) { return default; }
    public virtual bool CanEditCubeAt(IntVector pos) { return default; }
}
