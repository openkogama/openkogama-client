using System;
using Microsoft.Win32.SafeHandles;

namespace CSUACSelfElevation
{
    internal class SafeTokenHandle : SafeHandleZeroOrMinusOneIsInvalid
    {
        private SafeTokenHandle() : base(true) { }
        internal SafeTokenHandle(IntPtr handle) : base(true) { }

        internal static extern bool CloseHandle(IntPtr handle);
        protected override bool ReleaseHandle() { return default; }
    }
}
