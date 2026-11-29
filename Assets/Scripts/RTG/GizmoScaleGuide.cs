using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class GizmoScaleGuide
    {
        private GizmoScaleGuideLookAndFeel _lookAndFeel;
        private GizmoScaleGuideLookAndFeel _sharedLookAndFeel;

        public GizmoScaleGuideLookAndFeel LookAndFeel { get => default; }
        public GizmoScaleGuideLookAndFeel SharedLookAndFeel { get => default; set { } }

        public GizmoScaleGuide() { }

        public void Render(IEnumerable<GameObject> gameObjects, Camera camera) { }
    }
}
