using CloudNotify.Contracts.Notifications;
using CloudNotify.Domain.Notification.Enums;
using FluentValidation;

namespace CloudNotify.Api.Validators
{
    public sealed class CreateNotificationRequestValidator
    : AbstractValidator<CreateNotificationRequest>
    {
        public CreateNotificationRequestValidator()
        {
            RuleFor(x => x.Channel)
                .Must(channel => Enum.IsDefined((NotificationChannel)channel))
                .WithMessage("Invalid notification channel.");

            RuleFor(x => x.Recipient)
                .NotEmpty()
                .WithMessage("Recipient is required.");

            RuleFor(x => x.Message)
                .NotEmpty()
                .WithMessage("Message is required.");

            RuleFor(x => x.IdempotencyKey)
                .NotEmpty()
                .WithMessage("Idempotency key is required.")
                .MaximumLength(200)
                .WithMessage("Idempotency key cannot exceed 200 characters.");

            RuleFor(x => x.Subject)
                .NotEmpty()
                .WithMessage("Subject is required for email notifications.")
                .When(x => x.Channel == (int)NotificationChannel.Email);
        }
    }
}
