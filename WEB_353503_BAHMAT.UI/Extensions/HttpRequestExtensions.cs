using Microsoft.AspNetCore.Http;

namespace WEB_353503_BAHMAT.UI.Extensions
{
    public static class HttpRequestExtensions
    {
        public static bool IsAjaxRequest(this HttpRequest request)
        {
            if (request == null)
            {
                return false;
            }

            return request.Headers["x-requested-with"] == "XMLHttpRequest";
        }
    }
}

