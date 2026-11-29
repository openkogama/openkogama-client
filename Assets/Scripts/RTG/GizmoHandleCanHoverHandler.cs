using System;

namespace RTG
{
    public delegate void GizmoHandleCanHoverHandler(int handleId, Gizmo ownerGizmo, GizmoHandleHoverData handleHoverData, YesNoAnswer answer);
}
