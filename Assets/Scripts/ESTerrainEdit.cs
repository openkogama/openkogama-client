using System;

internal class ESTerrainEdit : ESStateBase
{
    private MVCubeModelPrototypeTerrain terrain;

    public ESTerrainEdit() { }

    public override void Enter(EditorStateMachine e) { }
    public override void Execute(EditorStateMachine esm) { }
    private bool SelectedObject(EditorStateMachine esm, VoxelHit targetHit, bool woPickSuccess, bool selectionAllowedByLogicEnabled) { return default; }
    private bool SelectedObjectLink(EditorStateMachine esm, bool didHitObject, float hitDistance, bool selectionAllowedByLogicEnabled) { return default; }
    private bool ResettingTerrain(VoxelHit targetHit) { return default; }
    public override void Exit(EditorStateMachine e) { }
}
