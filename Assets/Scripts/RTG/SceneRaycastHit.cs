using System;

namespace RTG
{
    public class SceneRaycastHit
    {
        private GameObjectRayHit _objectHit;
        private XZGridRayHit _gridHit;

        public bool WasAnythingHit { get => default; }
        public bool WasAnObjectHit { get => default; }
        public bool WasGridHit { get => default; }
        public GameObjectRayHit ObjectHit => _objectHit;
        public XZGridRayHit GridHit => _gridHit;

        public SceneRaycastHit(GameObjectRayHit objectRayHit, XZGridRayHit gridRayHit) { }
    }
}
