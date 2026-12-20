using System.Net;

namespace Unova.Contracts.Responses;

public record MiddlewareExceptionResponse(HttpStatusCode StatusCode, string Message);