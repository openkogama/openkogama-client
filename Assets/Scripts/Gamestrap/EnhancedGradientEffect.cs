using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Gamestrap
{
    [AddComponentMenu("UI/Gamestrap UI/Enhanced Gradient")]
    public class EnhancedGradientEffect : BaseMeshEffect
    {
        public Color top;
        public Color bottom;

        public EnhancedGradientEffect() { }

        public override void ModifyMesh(VertexHelper vh) { }
        public void ModifyVertices(List<UIVertex> vertexList) { }
    }
}
