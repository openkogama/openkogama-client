using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes;

namespace MV.WorldObject.KogamaSettings.KogamaSettingsCore
{
    public static class KogamaSettingTools
    {
        public static KogamaSettingWrapperBase CreatePrototypeWithUserValues(Dictionary<object, object> userValuesDict, KogamaSettingWrapperBase prototypeRoot, Func<KeyValuePair<object, object>, KogamaSettingValueWrapperBase, KogamaSettingsCollectionBase, KogamaSettingValueWrapperBase> factoryFunc) { return default; }
        public static KogamaSettingWrapperBase CreateDeepCopy(KogamaSettingWrapperBase source, Func<KeyValuePair<object, object>, KogamaSettingValueWrapperBase, KogamaSettingsCollectionBase, KogamaSettingValueWrapperBase> factoryFunc) { return default; }
        public static void OverrideValues(KogamaSettingWrapperBase target, KogamaSettingWrapperBase source) { }
        public static KogamaSettingWrapperBase CreateFromValues(Dictionary<object, object> values, KogamaSettingWrapperBase prototypeRoot, Func<KeyValuePair<object, object>, KogamaSettingValueWrapperBase, KogamaSettingsCollectionBase, KogamaSettingValueWrapperBase> factoryFunc) { return default; }
        public static void Traverse(KogamaSettingWrapperBase root, Action<KogamaSettingWrapperBase> callback) { }
        public static Dictionary<object, object> KogamaSettingsToDictionary(KogamaSettingWrapperBase obj) { return default; }
        public static Dictionary<object, object> GetSubTree(KogamaSettingWrapperBase obj) { return default; }
        public static Dictionary<object, object> GetSettingBranch(KogamaSettingWrapperBase obj) { return default; }
        private static void KogamaSettingsToDictionary(KogamaSettingWrapperBase obj, Dictionary<object, object> settingsDictionary) { }
        private static KogamaSettingWrapperBase CreateFromValues(KeyValuePair<object, object> valuePair, KogamaSettingWrapperBase prototype, KogamaSettingsCollectionBase parent, Func<KeyValuePair<object, object>, KogamaSettingValueWrapperBase, KogamaSettingsCollectionBase, KogamaSettingValueWrapperBase> factoryFunc) { return default; }
    }
}
