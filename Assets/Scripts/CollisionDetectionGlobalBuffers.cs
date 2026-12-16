using System;
using UnityEngine;

public static class CollisionDetectionGlobalBuffers
{
    private const int MAX_BUFFER_SIZE = 128;
    public static readonly UnityEngine.RaycastHit[] rayHitBuffer = new RaycastHit[128];
    public static readonly Collider[] colliderBuffer = new Collider[128];

    static CollisionDetectionGlobalBuffers() { }
}
