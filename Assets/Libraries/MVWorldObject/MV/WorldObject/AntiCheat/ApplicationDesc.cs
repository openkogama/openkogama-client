using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject.AntiCheat
{
    public class ApplicationDesc
    {
        private string programName;
        private bool strictComparison;
        public RegistryKey[] associatedRegistryKeys;

        public string ProgramName { get => default; set { } }
        public string ExeCertSubjectName { get; set; }
        public bool StrictComparison { get => default; }

        public class RegistryKey
        {
            private string name;
            private bool strictComparison;

            public string Name { get => default; }

            public RegistryKey() { }
        }

        public ApplicationDesc() { }
        public ApplicationDesc(string displayName, string exeCertSubjectName, bool strictNameComparison, RegistryKey[] associatedRegKeys) { }
    }
}
