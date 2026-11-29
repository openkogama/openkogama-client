using System;

namespace RTG
{
    public interface IGizmoPlaneSlider3DController
    {
        void UpdateHandles();
        void UpdateTransforms(float zoomFactor);
        void UpdateEpsilons(float zoomFactor);
    }
}
