using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class RTMeshDb : Singleton<RTG.RTMeshDb>
    {
        private Dictionary<Mesh, RTMesh> _meshes = new Dictionary<Mesh, RTMesh>();

        public RTMeshDb() { }

        public bool Contains(RTMesh rtMesh) { return default; }
        public bool Contains(Mesh unityMesh) { return default; }
        public void SetMeshDirty(Mesh unityMesh) { }
        public RTMesh GetRTMesh(Mesh unityMesh) { return default; }
        public void OnMeshWillBeDestroyed(Mesh unityMesh) { }
        private RTMesh CreateRTMesh(Mesh unityMesh) { return default; }
    }
}
