using CloudNotify.Application.Exceptions;
using CloudNotify.Domain.Common.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CloudNotify.Api.Common.ExceptionHandling
{
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        private readonly IProblemDetailsService _problemDetailsService;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger,
            IProblemDetailsService problemDetailsService)
        {
            _logger = logger;
            _problemDetailsService = problemDetailsService;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var (statusCode, title, detail, errorCode) = exception switch
            {
                NotFoundException ex =>
                    (StatusCodes.Status404NotFound,
                     "Resource not found",
                     ex.Message,
                     ex.ErrorCode),

                DuplicateException ex =>
                    (StatusCodes.Status409Conflict,
                     "Duplicate resource",
                     ex.Message,
                     ex.ErrorCode),

                BusinessRuleException ex =>
                    (StatusCodes.Status400BadRequest,
                     "Business rule violation",
                     ex.Message,
                     ex.ErrorCode),

                ConcurrencyConflictException ex =>
                    (StatusCodes.Status409Conflict,
                     "Concurrency conflict",
                     ex.Message,
                     ex.ErrorCode),

                IntegrityException ex =>
                    (StatusCodes.Status400BadRequest,
                     "Data integrity violation",
                     ex.Message,
                     ex.ErrorCode),

                DomainRuleViolationException ex =>
                    (StatusCodes.Status400BadRequest,
                    "Domain rule violation",
                    ex.Message,
                    "DOMAIN_RULE_VIOLATION"),

                _ =>
                    (StatusCodes.Status500InternalServerError,
                     "Internal server error",
                     "An unexpected error occurred. Please try again later.",
                     "INTERNAL_SERVER_ERROR")
            };

            if (statusCode >= 500)
            {
                _logger.LogError(
                    exception,
                    "An unexpected error occurred. TraceId: {TraceId}",
                    httpContext.TraceIdentifier);
            }
            else
            {
                _logger.LogWarning(
                    "Request failed with {ErrorCode}. TraceId: {TraceId}. Message: {Message}",
                    errorCode,
                    httpContext.TraceIdentifier,
                    exception.Message);
            }

            httpContext.Response.StatusCode = statusCode;

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            };

            problemDetails.Extensions["traceId"] =
                httpContext.TraceIdentifier;

            problemDetails.Extensions["errorCode"] = errorCode;

            await _problemDetailsService.WriteAsync(
                new ProblemDetailsContext
                {
                    HttpContext = httpContext,
                    ProblemDetails = problemDetails
                });

            return true;
        }
    }
}
