using System;

namespace Sentry
{
    public class Dsn
    {
        private System.Uri _uri;
        public System.Uri callUri;
        public string secretKey;
        public string publicKey;

        public Dsn(string dsn) { }
    }
}
