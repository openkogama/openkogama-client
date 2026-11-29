using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using UnityEngine;

namespace MV.WorldObject
{
    public abstract class MVWorldObject
    {
        protected int id;
        protected int groupId;
        protected int itemId;
        internal bool inputState;
        internal List<Link> outputLinkRefs;
        internal List<Link> inputLinkRefs;
        internal List<ObjectLink> objectLinkRefs;
        private int ownerActorNr;
        private int previewOwnerProfileId;
        private Vector3 position;
        private Quaternion rotation;
        private Vector3 scale;
        private WorldObjectType type;
        internal Dictionary<object, object> data;
        private Dictionary<object, object> runTimeData;
        private int timestamp;
        public Action<List<Link>> OnInputLinkChanged;
        public Action<List<Link>> OnOutputLinkChanged;

        public int Id { get => default; }
        public int GroupId { get => default; set { } }
        public int ItemId { get => default; set { } }
        public int OwnerActorNr { get => default; set { } }
        public int PreviewOwnerProfileId { get => default; set { } }
        public virtual Vector3 Position { get => default; set { } }
        public virtual Quaternion Rotation { get => default; set { } }
        public virtual Vector3 Scale { get => default; set { } }
        public virtual Vector3 WorldPosition { get => default; }
        public virtual Quaternion WorldRotation { get => default; }
        public WorldObjectType WorldObjectType { get => default; set { } }
        public Dictionary<object, object> Data { get => default; set { } }
        public virtual Dictionary<object, object> RunTimeData { get => default; set { } }
        public List<Link> InputLinkRefs { get => default; }
        public List<Link> OutputLinkRefs { get => default; }
        public List<ObjectLink> ObjectLinkRefs { get => default; }
        public bool InputState { get => default; }
        public virtual bool HasOutputConnector { get => default; }
        public virtual bool HasInputConnector { get => default; }
        public virtual bool HasObjectConnector { get => default; }

        public MVWorldObject() { }

        public virtual void OnInputStateChanged() { }
        public virtual void Reset() { }
        public virtual void OnObjectLinkChanged(ObjectLinkChangeType changeType, ObjectLink objectLink) { }
        public virtual bool IsSingletonObject() { return default; }
        public Dictionary<object, object> DeepCopyWorldObjectDataParameters() { return default; }
        protected void GetLinksForClone(List<int> links) { }
        protected void GetObjectLinksForClone(List<int> objectLinks) { }
        public void AddOutputLink(Link link) { }
        public void AddInputLink(Link link) { }
        public bool AddObjectLink(ObjectLink link) { return default; }
        public bool RemoveOutputLink(Link link) { return default; }
        public bool RemoveInputLink(Link link) { return default; }
        public bool RemoveObjectLink(ObjectLink link) { return default; }
        public bool ContainObjectLink(ObjectLink link) { return default; }
        private int GetIndexOfObjectLink(ObjectLink link) { return default; }
        public virtual MVWorldObject ShallowCopy() { return default; }
        public virtual MVWorldObject DeepCopy() { return default; }
        public override string ToString() { return default; }
        public virtual void PartialUpdateWOData(Dictionary<object, object> newWOData) { }
        public virtual void PartialRemoveFromWOData(Dictionary<object, object> dataToRemove) { }
    }
}
