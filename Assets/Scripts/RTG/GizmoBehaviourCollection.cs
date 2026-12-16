using System;
using System.Collections;
using System.Collections.Generic;

namespace RTG
{
    public class GizmoBehaviourCollection : IEnumerable
    {
        private List<IGizmoBehaviour> _behaviours = new List<IGizmoBehaviour>();

        public int Count { get => default; }

        public GizmoBehaviourCollection() { }

        public bool Add(IGizmoBehaviour behaviour) { return default; }
        public bool Remove(IGizmoBehaviour behaviour) { return default; }
        public Type GetFirstBehaviourOfType<Type>() where Type : class, IGizmoBehaviour { return default; }
        public IGizmoBehaviour GetFirstBehaviourOfType(System.Type behaviourType) { return default; }
        public List<Type> GetBehavioursOfType<Type>() where Type : class, IGizmoBehaviour { return default; }
        public List<IGizmoBehaviour> GetBehavioursOfType(System.Type behaviourType) { return default; }
        public bool Contains(IGizmoBehaviour behaviour) { return default; }
        public IEnumerator<IGizmoBehaviour> GetEnumerator() { return default; }
        IEnumerator IEnumerable.GetEnumerator() { return default; }
    }
}
