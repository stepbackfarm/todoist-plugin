
using System;
using System.Net;
using System.Net.Http;

namespace ProductiveLifeManager.Core.Clients
{
    /// <summary>
    /// Represents errors that occur during API calls.
    /// </summary>
    public class ApiException : Exception
    {
        /// <summary>
        /// Gets the HTTP status code associated with the error.
        /// </summary>
        public HttpStatusCode StatusCode { get; }

        /// <summary>
        /// Gets the content of the error response from the API.
        /// </summary>
        public string Content { get; }

        public ApiException(string message, HttpStatusCode statusCode, string content, Exception innerException)
            : base(message, innerException)
        {
            StatusCode = statusCode;
            Content = content;
        }
    }
}
