using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace backend_asp_template.Helpers.Exceptions
{
    public class AppException : Exception
    {
        public int StatusCode { get; }
        public string Title { get; }
        public string Type { get; }
        public IDictionary<string, string[]>? Errors { get; }

        public AppException(
            int statusCode,
            string title,
            string detail,
            string? type = null,
            IDictionary<string, string[]>? errors = null,
            Exception? innerException = null)
            : base(detail, innerException)
        {
            StatusCode = statusCode;
            Title = title;
            Type = type ?? $"https://httpstatuses.com/{statusCode}";
            Errors = errors;
        }
    }

    public class BadRequestException : AppException
    {
        public BadRequestException(string detail, IDictionary<string, string[]>? errors = null)
            : base(StatusCodes.Status400BadRequest, "Bad Request", detail, "https://tools.ietf.org/html/rfc9110#section-15.5.1", errors)
        {
        }
    }

    public class NotFoundException : AppException
    {
        public NotFoundException(string detail)
            : base(StatusCodes.Status404NotFound, "Not Found", detail, "https://tools.ietf.org/html/rfc9110#section-15.5.5")
        {
        }
    }

    public class ConflictException : AppException
    {
        public ConflictException(string detail)
            : base(StatusCodes.Status409Conflict, "Conflict", detail, "https://tools.ietf.org/html/rfc9110#section-15.5.10")
        {
        }
    }

    public class UnprocessableEntityException : AppException
    {
        public UnprocessableEntityException(string detail, IDictionary<string, string[]>? errors = null)
            : base(StatusCodes.Status422UnprocessableEntity, "Unprocessable Entity", detail, "https://tools.ietf.org/html/rfc4918#section-11.2", errors)
        {
        }
    }
}
