using System;
using System.Net;

namespace ProductiveLifeManager.Core.Exceptions
{
    public class ApiException : Exception
    {
        public HttpStatusCode StatusCode { get; }
        public string? Content { get; }

        public ApiException(HttpStatusCode statusCode, string? content, string message, Exception? innerException)
            : base(message, innerException)
        {
            StatusCode = statusCode;
            Content = content;
        }

        public ApiException(HttpStatusCode statusCode, string? content, string message)
            : base(message)
        {
            StatusCode = statusCode;
            Content = content;
        }

        public ApiException(string message, Exception? innerException)
            : base(message, innerException)
        {
            StatusCode = HttpStatusCode.InternalServerError;
        }

        public ApiException(string message)
            : base(message)
        {
            StatusCode = HttpStatusCode.InternalServerError;
        }
    }
}
