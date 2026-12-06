using System;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace CSUACSelfElevation
{
    internal class SafeTokenHandle : SafeHandleZeroOrMinusOneIsInvalid
    {
        private SafeTokenHandle()
            : base(ownsHandle: true)
        {
        }

        internal SafeTokenHandle(IntPtr handle)
            : base(ownsHandle: true)
        {
            SetHandle(handle);
        }

        internal static extern bool CloseHandle(IntPtr handle);

        protected override bool ReleaseHandle()
        {
            return CloseHandle(handle);
        }
    }
}
