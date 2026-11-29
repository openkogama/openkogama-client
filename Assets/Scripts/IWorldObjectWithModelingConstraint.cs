using System;

public interface IWorldObjectWithModelingConstraint
{
    IModelingConstraint GetModelConstaint(MVCubeModelInstance cubeModel);
}
