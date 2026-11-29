using System;

namespace RTG
{
    public enum GizmosEnginePipelineStage
    {
        Update = 0,
        PostUpdate = 1,
        Render = 2,
        PostRender = 3,
        GUI = 4,
        PostGUI = 5
    }
}
