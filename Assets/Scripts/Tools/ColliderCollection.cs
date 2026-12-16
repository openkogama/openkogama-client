using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Tools
{
    public class ColliderCollection : IReadOnlyCollection<Collider>
    {
        private readonly LinkedList<Collider> colliders = new LinkedList<Collider>();
        private readonly Collider baseCollider;
        private Collider activeCollider;

        public int Count => colliders.Count;
        public Collider Base => baseCollider;
        public Collider Active => activeCollider;

        public ColliderCollection(Collider baseCollider)
        {
            colliders.AddLast(baseCollider);
            this.baseCollider = baseCollider;
            activeCollider = baseCollider;
        }

        public void SetActiveCollider(Collider collider)
        {
            colliders.Remove(collider);
            colliders.AddLast(collider);
            activeCollider = collider;
        }

        public bool RemoveCollider(Collider collider)
        {
            if (collider == baseCollider)
            {
                return false;
            }
            bool result = colliders.Remove(collider);
            activeCollider = colliders.Last.Value;
            return result;
        }

        IEnumerator<Collider> IEnumerable<Collider>.GetEnumerator()
        {
            return colliders.GetEnumerator();
        }

        public IEnumerator GetEnumerator()
        {
            return colliders.GetEnumerator();
        }

        public void CopyTo(Array array, int index)
        {
            ((ICollection)colliders).CopyTo(array, index);
        }
    }
}
