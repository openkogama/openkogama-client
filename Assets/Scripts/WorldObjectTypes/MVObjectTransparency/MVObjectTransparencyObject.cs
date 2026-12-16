using System;
using UnityEngine;

namespace WorldObjectTypes.MVObjectTransparency
{
    public class MVObjectTransparencyObject : ObjectPrefab
    {
        [SerializeField]
        private ObjectTransparency objectTransparency;

        public ObjectTransparency ObjectTransparency => objectTransparency;

        public MVObjectTransparencyObject() { }
    }
}
