using System;
using UnityEngine;

public class ModelCursor3D : ModelCursor
{
    private IndentArea indentArea;

    public IndentArea IndentArea { get => default; }
    public override bool CursorVisible { get => default; set { } }

    public ModelCursor3D(Vector3[] cubeCorners) : base(default(Vector3[])) { }

    public void SetIndentAreaSize(float size) { }
    public void UpdateCursor(CubePickingInfo movingEdgeCube, CubePickingInfo selectedCube, GameObject targetGameObject, BuildState buildState, bool addCube) { }
    public override void Remove() { }
}
