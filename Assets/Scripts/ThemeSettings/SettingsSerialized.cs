using System;

namespace ThemeSettings
{
    public class SettingsSerialized : SettingsWrapper
    {
        private WorldObjectClientRef<ThemeWorldObject> worldObjectRef;

        public SettingsSerialized(int woid) { }

        public override void CommitChanges() { }
    }
}
