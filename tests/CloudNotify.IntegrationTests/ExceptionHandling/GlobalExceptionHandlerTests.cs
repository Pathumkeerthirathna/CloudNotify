using CloudNotify.Api.Common.ExceptionHandling;
using CloudNotify.Application.Exceptions;
using CloudNotify.Domain.Common.Exceptions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace CloudNotify.IntegrationTests.ExceptionHandling
{
    public sealed class GlobalExceptionHandlerTests : IAsyncLifetime
    {
        private WebApplication _app = null!;
        private HttpClient _client = null!;

        public async Task InitializeAsync()
        {
            var builder = WebApplication.CreateBuilder();

            builder.WebHost.UseTestServer();

            builder.Services.AddApiExceptionHandling();

            _app = builder.Build();

            _app.UseExceptionHandler();

            _app.MapGet("/test/domain-rule", () =>
            {
                throw new DomainRuleViolationException(
                    "A sent notification cannot be scheduled for retry.");
            });

            _app.MapGet("/test/not-found", () =>
            {
                throw new NotFoundException("Notification was not found.");
            });

            _app.MapGet("/test/duplicate", () =>
            {
                throw new DuplicateException("Duplicate notification.");
            });

            _app.MapGet("/test/business-rule", () =>
            {
                throw new BusinessRuleException("Invalid notification operation.");
            });

            _app.MapGet("/test/concurrency", () =>
            {
                throw new ConcurrencyConflictException(
                    "Notification was modified by another request.");
            });

            _app.MapGet("/test/integrity", () =>
            {
                throw new IntegrityException(
                    "Notification data violates an integrity rule.");
            });

            _app.MapGet("/test/unexpected", () =>
            {
                throw new InvalidOperationException(
                    "Sensitive internal exception details.");
            });

            await _app.StartAsync();

            _client = _app.GetTestClient();
        }

        [Fact]
        public async Task DomainRuleViolationException_ShouldReturn400()
        {
            await AssertProblemAsync(
                "/test/domain-rule",
                HttpStatusCode.BadRequest,
                "DOMAIN_RULE_VIOLATION");
        }

        [Fact]
        public async Task NotFoundException_ShouldReturn404()
        {
            await AssertProblemAsync(
                "/test/not-found",
                HttpStatusCode.NotFound,
                "RESOURCE_NOT_FOUND");
        }

        [Fact]
        public async Task DuplicateException_ShouldReturn409()
        {
            await AssertProblemAsync(
                "/test/duplicate",
                HttpStatusCode.Conflict,
                "DUPLICATE_RESOURCE");
        }

        [Fact]
        public async Task BusinessRuleException_ShouldReturn400()
        {
            await AssertProblemAsync(
                "/test/business-rule",
                HttpStatusCode.BadRequest,
                "BUSINESS_RULE_VIOLATION");
        }

        [Fact]
        public async Task ConcurrencyConflictException_ShouldReturn409()
        {
            await AssertProblemAsync(
                "/test/concurrency",
                HttpStatusCode.Conflict,
                "CONCURRENCY_CONFLICT");
        }

        [Fact]
        public async Task IntegrityException_ShouldReturn400()
        {
            await AssertProblemAsync(
                "/test/integrity",
                HttpStatusCode.BadRequest,
                "DATA_INTEGRITY_VIOLATION");
        }

        [Fact]
        public async Task UnexpectedException_ShouldReturn500_WithoutExposingInternalDetails()
        {
            var response = await _client.GetAsync("/test/unexpected");

            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);

            var problem = await response.Content.ReadFromJsonAsync<JsonElement>();

            Assert.Equal(
                "INTERNAL_SERVER_ERROR",
                problem.GetProperty("errorCode").GetString());

            Assert.Equal(
                "An unexpected error occurred. Please try again later.",
                problem.GetProperty("detail").GetString());

            Assert.DoesNotContain(
                "Sensitive internal exception details",
                response.Content.ReadAsStringAsync().GetAwaiter().GetResult());
        }

        private async Task AssertProblemAsync(
            string path,
            HttpStatusCode expectedStatus,
            string expectedErrorCode)
        {
            var response = await _client.GetAsync(path);

            Assert.Equal(expectedStatus, response.StatusCode);

            var problem = await response.Content.ReadFromJsonAsync<JsonElement>();

            Assert.Equal(
                (int)expectedStatus,
                problem.GetProperty("status").GetInt32());

            Assert.Equal(
                expectedErrorCode,
                problem.GetProperty("errorCode").GetString());

            Assert.False(
                string.IsNullOrWhiteSpace(
                    problem.GetProperty("traceId").GetString()));
        }

        public async Task DisposeAsync()
        {
            _client.Dispose();
            await _app.DisposeAsync();
        }
    }
}
