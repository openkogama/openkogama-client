using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Gamestrap
{
    [AddComponentMenu("UI/Gamestrap UI/Enhanced Gradient")]
    public class EnhancedGradientEffect : BaseMeshEffect
    {
        public Color top = Color.white;
        public Color bottom = Color.white;

        public EnhancedGradientEffect() { }

        public override void ModifyMesh(VertexHelper vh) { }
        public void ModifyVertices(List<UIVertex> vertexList) { }
    }
}
