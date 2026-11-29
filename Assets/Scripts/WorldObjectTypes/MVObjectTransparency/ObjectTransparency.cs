using System;
using UnityEngine;

namespace WorldObjectTypes.MVObjectTransparency
{
    public class ObjectTransparency : MonoBehaviour
    {
        public MVObjectTransparency woObjectTransparency;

        public bool IsDrawingEnabled { get; set; }
        public float Transparency { get; set; }

        public ObjectTransparency() { }

        public void Initialize() { }
    }
}
