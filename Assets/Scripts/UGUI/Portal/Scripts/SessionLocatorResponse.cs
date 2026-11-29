using System;
using UnityEngine.Scripting;

namespace UGUI.Portal.Scripts
{
    public class SessionLocatorResponse
    {
        public string hostName;
        public string id;
        public int objectID;
        public int profileID;
        public string serverIP;
        public string sessionID;
        public string sessionToken;
        public string token;
        public int udpPort;
        public int wsPort;
        public int wssPort;

        [Preserve]
        public SessionLocatorResponse() { }
    }
}
