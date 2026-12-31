using Carter;
using CloudNotify.Application.Notifications.CreateNotification;
using CloudNotify.Contracts.Notifications;
using CloudNotify.Domain.Notification.Enums;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Wolverine;

namespace CloudNotify.Api.Endpoints.Notifications
{
    public class NotificationModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/notifications", CreateNotification);
        }


        private static async Task<IResult> CreateNotification(
        CreateNotificationRequest request,
        [FromServices] IValidator<CreateNotificationRequest> validator,
        IMessageBus bus,
        CancellationToken cancellationToken)
        {

            var validationResult = await validator.ValidateAsync(
            request,
            cancellationToken);

            if (!validationResult.IsValid)
            {
                return Results.ValidationProblem(
                    validationResult.ToDictionary());
            }

            // Development only. Replace with authenticated tenant context.
            var tenantId = Guid.Parse(
                "11111111-1111-1111-1111-111111111111");

            var command = new CreateNotificationCommand(
                TenantId: tenantId,
                Channel: (NotificationChannel)request.Channel,
                Recipient: request.Recipient,
                Subject: request.Subject,
                Message: request.Message,
                IdempotencyKey: request.IdempotencyKey);

            var notificationId = await bus.InvokeAsync<Guid>(
                command,
                cancellationToken);

            return Results.Created(
                $"/api/notifications/{notificationId}",
                new { Id = notificationId });
        }


    }
}
