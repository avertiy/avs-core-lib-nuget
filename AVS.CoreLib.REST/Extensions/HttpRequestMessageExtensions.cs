#nullable enable
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using AVS.CoreLib.REST.RequestBuilders;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
namespace AVS.CoreLib.REST.Extensions
{
    public static class HttpRequestMessageExtensions
    {
        /// <summary>
        /// set headers.Accept "application/json"
        /// </summary>
        /// <param name="headers"></param>
        public static void AcceptApplicationJsonContent(this HttpRequestHeaders headers)
        {
            headers.Accept.Add(new MediaTypeWithQualityHeaderValue(MediaTypes.APPLICATION_JSON));
        }

        /// <summary>
        /// when u use request.Content = new StringContent(queryString) the media type by default is text/plain
        /// here by default media type is application/x-www-form-urlencoded
        /// </summary>
        public static void SetContent(this HttpRequestMessage request, string queryString, string mediaType = MediaTypes.FORM_URL_ENCODED)
        {
            request.Content = new StringContent(queryString, Encoding.UTF8, mediaType);
        }

        public static void SetContentAsFormUrlEncodedContent(this HttpRequestMessage request, IDictionary<string, string> data)
        {
            var formData = new FormUrlEncodedContent(data);
            request.Content = formData;
            request.Content.Headers.ContentType = new MediaTypeHeaderValue(MediaTypes.FORM_URL_ENCODED);
        }
    }
}
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member