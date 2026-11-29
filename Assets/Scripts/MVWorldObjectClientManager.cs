using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;

public abstract class MVWorldObjectClientManager : IWorldObjectManager
{
    protected readonly Dictionary<int, MVWorldObjectClient> worldObjects;
    protected readonly Queue<int> pendingUngroupQueue;
    protected readonly WorldObjectMapping worldObjectMapping;
    protected Dictionary<int, Action<object, WorldObjectDestroyedEventArgs>> woDestroyedEventSubscribers;
    protected Dictionary<System.Type, Action<object, WorldObjectCreatedEventArgs>> woCreatedEventSubscribers;
    private int rootGroupId;
    private Bounds worldBounds;
    public EventHandler<OnTransferOwnershipResponseEventArgs> OnWorldObjectTransferOwnershipResponse;
    public EventHandler<OnHierarchyLockedEventArgs> OnHierarchyLockedResponse;
    public EventHandler<OnTransferWosResponseEventArgs> OnTransferWosResponse;
    public EventHandler<CloneWorldObjectTreeResponseEventArgs> CloneWorldObjectTreeResponse;
    public EventHandler<EventArgs> OnResetWorldDone;

    public MoveableController MoveableController { get; private set; }
    public Bounds WorldBounds { get => default; }
    public int Count { get => default; }
    public MVGroup RootGroup { get => default; set { } }

    protected class WorldObjectMapping
    {
        private readonly Dictionary<WorldObjectType, HashSet<int>> worldObjectTypeSets;
        private readonly Dictionary<int, int> gameObjectIdToWorldObjectIdMap;
        private readonly Dictionary<System.Type, WorldObjectType> typeWorldObjectTypeMap;

        public WorldObjectMapping() { }

        public void AddWorldObjectToTypeSet(MVWorldObjectClient wo) { }
        public HashSet<int> GetWorldObjectTypeSet(WorldObjectType worldObjectType) { return default; }
        public void RemoveWorldObjectFromTypeSet(MVWorldObjectClient wo) { }
        public bool TryGetWorldObjectTypeFromObjectType(System.Type type, ref WorldObjectType worldObjectType) { return default; }
        public bool TryGetWorldObjectIDFromGameObjectID(int goId, out int woID) { woID = default; return default; }
        private void AddToGameObjectIDMap(MVWorldObjectClient wo) { }
        private void AddWorldObjectToTypeWorldObjectTypeMap(System.Type type, WorldObjectType worldObjectType) { }
        private void RemoveWorldObjectFromTypeWorldObjectTypeMap(System.Type type) { }
    }

    private class WOCMWorldObjectClientRef<T> : WorldObjectClientRef<T>
        where T : MVWorldObjectClient
    {
        public WOCMWorldObjectClientRef(int woId) : base(default(int)) { }
    }

    private class WOCMWorldObjectClientRef : WorldObjectClientRef
    {
        public WOCMWorldObjectClientRef(int woId) : base(default(int)) { }
    }

    public MVWorldObjectClientManager() { }

    public bool Contains(int woID) { return default; }
    public bool IsType(int woID, WorldObjectType worldObjectType) { return default; }
    public void GetAllWoIds(int id, HashSet<int> ids) { }
    public void UpdateWorldBounds(Bounds bounds) { }
    public List<MVWorldObjectClient> GetWorldObjectsByType(WorldObjectType type) { return default; }
    public int GetWoIDHighestInHierarchyWithComponent<T>(int woId) where T : Component { return default; }
    public T GetSingletonWorldObject<T>() where T : MVWorldObjectClient { return default; }
    public WorldObjectClientRef<T> GetSingletonWorldObjectRef<T>() where T : MVWorldObjectClient { return default; }
    private MVWorldObjectClient GetSingletonWorldObjectByType(WorldObjectType worldObjectType) { return default; }
    public static T GetEnabledMonoBehaviourHighestInHierarchy<T>(GameObject gameObject) where T : MonoBehaviour { return default; }
    public int GetWoIDWithLocalOwnerHighestInHierarchy(int woID) { return default; }
    public List<MVWorldObjectClient> GetBlueprintWorldObjectsByType(System.Type type) { return default; }
    public bool GetUnmodifiedWorldObject(KoGaMaPackageClient koGaMaPackageClient, ref int worldObjectId) { return default; }
    public MVWorldObjectClient GetWorldObjectClient(int id) { return default; }
    public T GetWorldObjectClient<T>(int id) where T : MVWorldObjectClient { return default; }
    public WorldObjectClientRef<T> GetWorldObjectClientRef<T>(int id) where T : MVWorldObjectClient { return default; }
    public static WorldObjectClientRef<MVWorldObjectClient> GetWorldObjectClientRefNullRefTyped() { return default; }
    public WorldObjectClientRef GetWorldObjectClientRef(int id) { return default; }
    public static WorldObjectClientRef GetWorldObjectClientRefNullRef() { return default; }
    public MVWorldObject GetWorldObject(int id) { return default; }
    public bool TryGetWorldObject(int id, out MVWorldObject worldObject) { worldObject = default; return default; }
    public MVWorldObjectClient GetWorldObjectClientRoot(int id) { return default; }
    public MVWorldObjectClient GetWorldObjectClientWhere(Func<MVWorldObjectClient, bool> predicate) { return default; }
    public IEnumerable<MVWorldObjectClient> GetWorldObjectClientsWhere(Func<MVWorldObjectClient, bool> predicate) { return default; }
    public MVWorldObjectClient GetWorldObjectByGoId(int goId) { return default; }
    public static MVWorldObjectClient GetMVObject(Transform t) { return default; }
    public static MVWorldObjectClient GetValidSpawnPoint() { return default; }
    private WorldObjectType GetSpawnPointTypeForNoneTeam() { return default; }
    public void SubscribeWODestroyedEvent(int woID, Action<object, WorldObjectDestroyedEventArgs> woDestroyedEventHandler) { }
    public void UnsubscribeWODestroyedEvent(int woID, Action<object, WorldObjectDestroyedEventArgs> woDestroyedEventHandler) { }
    public void SubscribeWOCreatedEvent(System.Type type, Action<object, WorldObjectCreatedEventArgs> woCreatedEventHandler) { }
    public void UnsubscribeWOCreatedEvent(System.Type type, Action<object, WorldObjectCreatedEventArgs> woCreatedEventHandler) { }
    public bool UnregisterWorldObject(int worldObjectId) { return default; }
    public void CloneWorldObjectTree(MVWorldObjectClient root, bool localOwner, bool setAsPreviewItem, bool cloneToRootGroup) { }
}
