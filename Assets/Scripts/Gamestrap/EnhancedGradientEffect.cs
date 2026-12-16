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

        public override void ModifyMesh(VertexHelper vh)
        {
            if (IsActive())
            {
                List<UIVertex> list = new List<UIVertex>();
                vh.GetUIVertexStream(list);
                ModifyVertices(list);
                vh.Clear();
                vh.AddUIVertexTriangleStream(list);
            }
        }

        public void ModifyVertices(List<UIVertex> vertexList)
        {
            if (!IsActive() || vertexList.Count == 0)
            {
                return;
            }
            float num = float.MaxValue;
            float num2 = float.MinValue;
            int count = vertexList.Count;
            for (int i = 0; i < count; i++)
            {
                float y = vertexList[i].position.y;
                if (y < num)
                {
                    num = y;
                }
                if (y > num2)
                {
                    num2 = y;
                }
            }
            float num3 = num2 - num;
            if (num3 == 0f)
            {
                for (int j = 0; j < vertexList.Count; j++)
                {
                    UIVertex value = vertexList[j];
                    value.color *= top;
                    vertexList[j] = value;
                }
                return;
            }
            for (int k = 0; k < vertexList.Count; k++)
            {
                UIVertex value2 = vertexList[k];
                value2.color *= Color.Lerp(top, bottom, 1f - (value2.position.y - num) / num3);
                vertexList[k] = value2;
            }
        }
    }
}
