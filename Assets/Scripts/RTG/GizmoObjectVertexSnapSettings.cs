using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class GizmoObjectVertexSnapSettings : Settings
    {
        [SerializeField]
        private int _snapDestinationLayers = -1;
        [SerializeField]
        private bool _canSnapToGrid = true;
        [SerializeField]
        private bool _canSnapToObjectVerts;

        public int SnapDestinationLayers
        {
            get
            {
                return _snapDestinationLayers;
            }
            set
            {
                _snapDestinationLayers = value;
            }
        }

        public bool CanSnapToGrid
        {
            get
            {
                return _canSnapToGrid;
            }
            set
            {
                _canSnapToGrid = value;
            }
        }

        public bool CanSnapToObjectVerts
        {
            get
            {
                return _canSnapToObjectVerts;
            }
            set
            {
                _canSnapToObjectVerts = value;
            }
        }

        public GizmoObjectVertexSnapSettings() { }

        public bool IsLayerSnapDestination(int objectLayer) { return default; }
        public void SetLayerSnapDestination(int objectLayer, bool isSnapDestination) { }

        public void Transfer(GizmoObjectVertexSnapSettings destination)
        {
            destination._snapDestinationLayers = _snapDestinationLayers;
            destination._canSnapToGrid = _canSnapToGrid;
            destination._canSnapToObjectVerts = _canSnapToObjectVerts;
        }
    }
}
