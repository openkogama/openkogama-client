using System;
using MV.WorldObject.Subscription;

internal class ColorPicker : CubeModelTool
{
    private PickColorCursor cursor;
    private byte lastCubePicked;

    public ColorPicker() { }

    public override void Enter(CubeModelingStateMachine e)
    {
        cursor = new PickColorCursor(e.CubeCorners);
        lastCubePicked = byte.MaxValue;
    }

    public override void Execute(CubeModelingStateMachine e)
    {
        base.Execute(e);
        bool flag = true;
        if (e.SelectedCube != null)
        {
            byte b = e.SelectedCube.cube.FaceMaterials[0];
            bool booleanControlUp = MVInputWrapper.GetBooleanControlUp(KogamaControls.PointerSelect);
            if (booleanControlUp || b != lastCubePicked)
            {
                flag = MVGameControllerBase.Game.MaterialRepository.GetMaterial(b).isUnlocked || MVGameControllerBase.Game.LocalPlayer.SubscriptionRules.HasBenefit(SubscriptionBenefit.FreeBuildingMaterials);
                if (b != e.CurrentMaterialId && booleanControlUp)
                {
                    if (!flag)
                    {
                        cursor.UnlockMaterialToRemove();
                    }
                    else
                    {
                        e.CurrentMaterialId = b;
                    }
                }
            }
        }
        cursor.UpdateCursor(e.SelectedCube, e.TargetCubeModel, flag);
    }

    public override void Exit(CubeModelingStateMachine e)
    {
        HideCursor();
        lastCubePicked = byte.MaxValue;
    }

    public override void HideCursor()
    {
        cursor.Remove();
    }
}
