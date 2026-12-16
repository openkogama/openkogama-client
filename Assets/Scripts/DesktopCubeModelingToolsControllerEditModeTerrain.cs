using System;

public class DesktopCubeModelingToolsControllerEditModeTerrain : DesktopCubeModelingToolsController
{
    public DesktopCubeModelingToolsControllerEditModeTerrain() { }

    public override void SetupButtons()
    {
        editCube.onClick.AddListener(() =>
        {
            SetToolActive(CubeModelingEvent.EditCubes);
        });
        deletecube.onClick.AddListener(() =>
        {
            SetToolActive(CubeModelingEvent.DeleteCubes);
        });
        paintCube.onClick.AddListener(() =>
        {
            SetToolActive(CubeModelingEvent.PaintCubes);
        });
        pickCubeColor.onClick.AddListener(() =>
        {
            SetToolActive(CubeModelingEvent.ColorPicker);
        });
    }
}
