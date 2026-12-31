using CloudNotify.Infrastructure.Idempotency;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace CloudNotify.Infrastructure.Configurations
{
    public sealed class IdempotencyRecordConfiguration
    : IEntityTypeConfiguration<IdempotencyRecord>
    {
        public void Configure(EntityTypeBuilder<IdempotencyRecord> builder)
        {
            builder.ToTable("tblIdempotencyRecord", table =>
            {
                table.HasCheckConstraint(
                    "CK_IdempotencyRecord_ResourceId",
                    """
                    (Status = 2 AND ResourceId IS NOT NULL AND CompletedAtUtc IS NOT NULL)
                    """);
            });

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .ValueGeneratedNever();

            builder.Property(e => e.TenantId)
                .IsRequired();

            builder.Property(e => e.Operation)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(x => x.IdempotencyKey)
                .HasMaxLength(200)
                .UseCollation("Latin1_General_100_BIN2")
                .IsRequired();

            builder.Property(e => e.RequestHash)
                .HasMaxLength(64)
                .IsUnicode(false)
                .IsFixedLength()
                .IsRequired();

            builder.Property(e => e.Status)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(e => e.ResourceId)
                .IsRequired(false);

            builder.Property(e => e.CreatedAtUtc)
                .IsRequired();

            builder.Property(e => e.CompletedAtUtc)
                .IsRequired(false);

            builder.Property(e => e.ExpiresAtUtc)
                .IsRequired();

            builder.HasIndex(e => new
            {
                e.TenantId,
                e.Operation,
                e.IdempotencyKey
            })
            .IsUnique()
            .HasDatabaseName("UX_IdempotencyRecord_Tenant_Operation_Key");
        }
    }
}
