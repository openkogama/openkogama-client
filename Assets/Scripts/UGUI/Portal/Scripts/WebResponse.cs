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

        public static async Task<WebResponse> FromHttpResponseMessage(HttpResponseMessage httpResponseMessage)
        {
            WebResponse webResponse = new WebResponse();
            if (httpResponseMessage == null)
            {
                webResponse.IsOk = false;
                webResponse.ErrorMessage = "No response available";
                return webResponse;
            }
            webResponse.IsOk = httpResponseMessage.IsSuccessStatusCode;
            string text = await httpResponseMessage.Content.ReadAsStringAsync();
            if (webResponse.IsOk)
            {
                webResponse.Content = text;
            }
            else
            {
                webResponse.ErrorMessage = text;
            }
            return webResponse;
        }
    }
}
