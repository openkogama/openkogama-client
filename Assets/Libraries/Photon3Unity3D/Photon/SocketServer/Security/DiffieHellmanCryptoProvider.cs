using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Photon.SocketServer.Numeric;

namespace Photon.SocketServer.Security
{
    internal class DiffieHellmanCryptoProvider : ICryptoProvider
    {
        private static readonly BigInteger primeRoot;
        private readonly BigInteger prime;
        private readonly BigInteger secret;
        private Rijndael crypto;
        private byte[] sharedKey;

        public DiffieHellmanCryptoProvider(byte[] cryptoKey) { }
        static DiffieHellmanCryptoProvider() { }

        public void DeriveSharedKey(byte[] otherPartyPublicKey) { }
        public byte[] Encrypt(byte[] data, int offset, int count) { return default; }
        public byte[] Decrypt(byte[] data, int offset, int count) { return default; }
        public void Dispose() { }
        protected void Dispose(bool disposing) { }
        private BigInteger CalculateSharedKey(BigInteger otherPartyPublicKey) { return default; }
    }
}
