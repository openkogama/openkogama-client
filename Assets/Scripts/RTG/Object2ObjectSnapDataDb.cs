using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class Object2ObjectSnapDataDb : Singleton<RTG.Object2ObjectSnapDataDb>
    {
        private Dictionary<GameObject, Object2ObjectSnapData> _objectToSnapData = new Dictionary<GameObject, Object2ObjectSnapData>();

        public Object2ObjectSnapDataDb() { }

        public Object2ObjectSnapData GetObject2ObjectSnapData(GameObject gameObject) { return default; }
    }
}
