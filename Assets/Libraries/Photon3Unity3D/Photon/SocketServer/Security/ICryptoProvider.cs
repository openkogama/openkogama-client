using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Photon.SocketServer.Security
{
    internal interface ICryptoProvider : IDisposable
    {
        void DeriveSharedKey(byte[] otherPartyPublicKey);
        byte[] Encrypt(byte[] data, int offset, int count);
        byte[] Decrypt(byte[] data, int offset, int count);
    }
}
