using System;
using System.Collections;

namespace UGUI.Portal.Scripts
{
    public class SessionLocator
    {
        private readonly string url;

        public SessionLocator(string url) { }

        public IEnumerator CreateRequest(GameDto gameDto, Action<SessionLocatorResponse> onSuccess, Action<string> onError) { return default; }
    }
}
