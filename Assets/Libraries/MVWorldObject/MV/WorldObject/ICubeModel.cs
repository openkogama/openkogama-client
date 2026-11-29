using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using UnityEngine;

namespace MV.WorldObject
{
    public interface ICubeModel
    {
        Vector3 Scale { get; }

        CubeBase GetCubeBase(IntVector localPos);
        void AddCubeNetworkUpdate(IntVector pos, CubeBase cube);
        void RemoveCubeNetworkUpdate(IntVector pos);
    }
}
