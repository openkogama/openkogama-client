using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject;

namespace MV.WorldObject.KogamaSettings.KogamaSettingsCore.Client
{
    public class SettingsReporter
    {
        public readonly MVWorldObject worldObject;
        protected Dictionary<object, object> DeltaData;
        protected Dictionary<object, object> DeltaRemovalData;
        private Action<int, Dictionary<object, object>> partialDataUpdate;
        private Action<int, Dictionary<object, object>> partialDataRemove;

        public event Action<Dictionary<object, object>> OnValueRemovedLocal;
        public event Action<Dictionary<object, object>> OnValueChangedLocal;

        public SettingsReporter(MVWorldObject worldObject, Action<int, Dictionary<object, object>> partialDataUpdate, Action<int, Dictionary<object, object>> partialDataRemove) { }

        public void Submit() { }
        public void OnValueRemoved(Dictionary<object, object> deltaChange) { }
        public void OnValueChange(Dictionary<object, object> deltaChange) { }
    }
}
