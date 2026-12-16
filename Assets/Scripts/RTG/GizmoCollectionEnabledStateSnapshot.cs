using System;
using System.Collections.Generic;

namespace RTG
{
    public class GizmoCollectionEnabledStateSnapshot
    {
        private Dictionary<Gizmo, bool> _gizmoToState = new Dictionary<Gizmo, bool>();

        public GizmoCollectionEnabledStateSnapshot() { }

        public void Snapshot(IEnumerable<Gizmo> gizmos) { }
        public void Apply() { }
    }
}
