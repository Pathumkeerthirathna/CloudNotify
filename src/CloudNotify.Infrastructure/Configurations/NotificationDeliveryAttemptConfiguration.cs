using CloudNotify.Domain.Notification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Infrastructure.Configurations
{
    public sealed class NotificationDeliveryAttemptConfiguration
    : IEntityTypeConfiguration<NotificationDeliveryAttempt>
    {
        public void Configure(
            EntityTypeBuilder<NotificationDeliveryAttempt> builder)
        {
            builder.ToTable("tblNotificationDeliveryAttempt");

            // Primary key
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            // Foreign key
            builder.Property(x => x.NotificationId)
                .IsRequired();

            // Attempt number
            builder.Property(x => x.AttemptNumber)
                .IsRequired();

            // Provider
            builder.Property(x => x.Provider)
                .HasMaxLength(100)
                .IsRequired();

            // Timestamps
            builder.Property(x => x.StartedAt)
                .IsRequired();

            builder.Property(x => x.CompletedAt)
                .IsRequired(false);

            // Result
            builder.Property(x => x.IsSuccessful)
                .IsRequired();

            builder.Property(x => x.FailureReason)
                .HasMaxLength(2000)
                .IsRequired(false);

            // Prevent duplicate attempt numbers per notification
            builder.HasIndex(x => new
            {
                x.NotificationId,
                x.AttemptNumber
            })
            .IsUnique()
            .HasDatabaseName(
                "UX_DeliveryAttempt_NotificationId_AttemptNumber");
        }
    }
}
