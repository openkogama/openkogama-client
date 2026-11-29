using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace UGUI.Portal.Scripts
{
    public class WebResponse
    {
        public bool IsOk { get; set; }
        public string Content { get; set; }
        public string ErrorMessage { get; set; }

        public WebResponse() { }

        public static async Task<WebResponse> FromHttpResponseMessage(HttpResponseMessage httpResponseMessage) { return default; }
    }
}
