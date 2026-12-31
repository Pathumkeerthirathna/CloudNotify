using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CloudNotify.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ImproveIdempotencyConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "IdempotencyKey",
                table: "tblIdempotencyRecord",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                collation: "Latin1_General_100_BIN2",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddCheckConstraint(
                name: "CK_IdempotencyRecord_ResourceId",
                table: "tblIdempotencyRecord",
                sql: "(Status = 2 AND ResourceId IS NOT NULL AND CompletedAtUtc IS NOT NULL)\r\nOR\r\n(Status IN (1, 3) AND ResourceId IS NULL AND CompletedAtUtc IS NULL)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_IdempotencyRecord_ResourceId",
                table: "tblIdempotencyRecord");

            migrationBuilder.AlterColumn<string>(
                name: "IdempotencyKey",
                table: "tblIdempotencyRecord",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldCollation: "Latin1_General_100_BIN2");
        }
    }
}
