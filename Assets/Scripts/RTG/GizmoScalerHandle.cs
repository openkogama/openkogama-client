using System;
using System.Collections.Generic;

namespace RTG
{
    public class GizmoScalerHandle
    {
        private int _handleId;
        private List<int> _scaleDragAxisIndices;

        public int HandleId { get => default; }
        public List<int> ScaleDragAxisIndices { get => default; }

        public GizmoScalerHandle(int handleId, IEnumerable<int> scaleDragAxisIndices) { }

        public bool ContainsScaleDragAxisIndex(int scaleDragAxisIndex) { return default; }
    }
}
