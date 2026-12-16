using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace RTG
{
    public class RTScene : MonoSingleton<RTG.RTScene>
    {
        [SerializeField]
        private SceneSettings _settings = new SceneSettings();
        private List<IHoverableSceneEntityContainer> _hoverableSceneEntityContainers = new List<IHoverableSceneEntityContainer>();
        private SceneTree _sceneTree = new SceneTree();
        private HashSet<GameObject> _ignoredRootObjects = new HashSet<GameObject>();
        private List<GameObject> _childrenAndSelfBuffer = new List<GameObject>();
        private List<GameObject> _rootGameObjectsBuffer = new List<GameObject>();
        private List<GameObjectRayHit> _objectHitBuffer = new List<GameObjectRayHit>();

        public SceneSettings Settings => _settings;

        public RTScene() { }

        public void SetRootObjectIgnored(GameObject root, bool ignored) { }
        public void OnGameObjectWillBeDestroyed(GameObject gameObject) { }
        public AABB CalculateBounds() { return default; }
        public bool IsAnySceneEntityHovered() { return default; }

        public void RegisterHoverableSceneEntityContainer(IHoverableSceneEntityContainer container)
        {
            if (!_hoverableSceneEntityContainers.Contains(container))
            {
                _hoverableSceneEntityContainers.Add(container);
            }
        }

        public bool IsAnyUIElementHovered()
        {
            return GetHoveredUIElements().Count != 0;
        }

        public List<RaycastResult> GetHoveredUIElements() { return default; }

        public GameObject[] GetSceneObjects()
        {
            return FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        }

        public bool OverlapBox(OBB obb, List<GameObject> gameObjects) { return default; }
        public bool OverlapBox(OBB obb, SceneOverlapFilter overlapFilter, List<GameObject> gameObjects) { return default; }
        public SceneRaycastHit Raycast(Ray ray, SceneRaycastPrecision rtRaycastPrecision, SceneRaycastFilter raycastFilter) { return default; }
        public bool RaycastAllObjects(Ray ray, SceneRaycastPrecision rtRaycastPrecision, List<GameObjectRayHit> hits) { return default; }
        public bool RaycastAllObjectsSorted(Ray ray, SceneRaycastPrecision raycastPresicion, List<GameObjectRayHit> hits) { return default; }
        public bool RaycastAllObjectsSorted(Ray ray, SceneRaycastPrecision rtRaycastPrecision, SceneRaycastFilter raycastFilter, List<GameObjectRayHit> hits) { return default; }
        public GameObjectRayHit RaycastMeshObject(Ray ray, GameObject meshObject) { return default; }
        public GameObjectRayHit RaycastMeshObjectReverseIfFail(Ray ray, GameObject meshObject) { return default; }
        public GameObjectRayHit RaycastSpriteObject(Ray ray, GameObject spriteObject) { return default; }
        public XZGridRayHit RaycastSceneGridIfVisible(Ray ray) { return default; }
        public void Update_SystemCall() { }
    }
}
