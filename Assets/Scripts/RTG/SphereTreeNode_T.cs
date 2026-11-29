using System;
using UnityEngine;

namespace RTG
{
    public class SphereTreeNode<T>
    {
        private SphereTreeNode<T> _stackTop;
        private SphereTreeNode<T> _stackPrevious;
        private Sphere _sphere;
        private T _data;
        private SphereTreeNode<T> _parent;
        private SphereTreeNode<T>[] _children;
        private int _numChildren;

        public SphereTreeNode<T>[] Children { get => default; }
        public int NumChildren { get => default; }
        public bool IsLeaf { get => default; }
        public Sphere Sphere { get => default; set { } }
        public Vector3 Center { get => default; set { } }
        public float Radius { get => default; set { } }
        public SphereTreeNode<T> Parent { get => default; }
        public T Data { get => default; set { } }
        public SphereTreeNode<T> StackTop { get => default; }

        public SphereTreeNode() { }
        public SphereTreeNode(T data, Sphere sphere) { }

        public void StackPush(SphereTreeNode<T> node) { }
        public SphereTreeNode<T> StackPop() { return default; }
        public bool IsOutsideParent() { return default; }
        public SphereTreeNode<T> ClosestChild(SphereTreeNode<T> node) { return default; }
        public void SetParent(SphereTreeNode<T> newParent) { }
        public void EncapsulateChildrenBottomUp() { }
        public void DebugDraw() { }
    }
}
