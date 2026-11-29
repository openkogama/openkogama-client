using System;
using UnityEngine;

public class MVNetworkReporter : MVNetworkObject
{
    private long lastUpdateTimestamp;
    public bool suspendTransformReporting;
    private SendTransformData prevSendTransformData;
    private bool stopPackageSent;

    public override bool RemoveFromUpdate { get => default; }

    private struct SendTransformData : IEquatable<SendTransformData>
    {
        private Vector3 position;
        private byte[] rotation;

        public SendTransformData(Vector3 position, byte[] rotation) : this() { }

        public bool Equals(SendTransformData other) { return default; }
        public static bool operator ==(SendTransformData std1, SendTransformData std2) { return default; }
        public static bool operator !=(SendTransformData std1, SendTransformData std2) { return default; }
        public override bool Equals(object obj) { return default; }
        public override int GetHashCode() { return default; }
    }

    public MVNetworkReporter(MVWorldObjectClient owner) : base(default(MVWorldObjectClient)) { }

    public override void Update(MVNetworkGame game) { }
}
