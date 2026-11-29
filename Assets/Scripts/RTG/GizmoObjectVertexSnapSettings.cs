using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class GizmoObjectVertexSnapSettings : Settings
    {
        [SerializeField]
        private int _snapDestinationLayers;
        [SerializeField]
        private bool _canSnapToGrid;
        [SerializeField]
        private bool _canSnapToObjectVerts;

        public int SnapDestinationLayers { get => default; set { } }
        public bool CanSnapToGrid { get => default; set { } }
        public bool CanSnapToObjectVerts { get => default; set { } }

        public GizmoObjectVertexSnapSettings() { }

        public bool IsLayerSnapDestination(int objectLayer) { return default; }
        public void SetLayerSnapDestination(int objectLayer, bool isSnapDestination) { }
        public void Transfer(GizmoObjectVertexSnapSettings destination) { }
    }
}
