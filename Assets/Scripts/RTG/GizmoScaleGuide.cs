using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class GizmoScaleGuide
    {
        private GizmoScaleGuideLookAndFeel _lookAndFeel = new GizmoScaleGuideLookAndFeel();
        private GizmoScaleGuideLookAndFeel _sharedLookAndFeel;

        public GizmoScaleGuideLookAndFeel LookAndFeel { get => default; }

        public GizmoScaleGuideLookAndFeel SharedLookAndFeel
        {
            get
            {
                return _sharedLookAndFeel;
            }
            set
            {
                _sharedLookAndFeel = value;
            }
        }

        public GizmoScaleGuide() { }

        public void Render(IEnumerable<GameObject> gameObjects, Camera camera) { }
    }
}
