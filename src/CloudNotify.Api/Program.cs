using Carter;
using CloudNotify.Api.Common.ExceptionHandling;
using CloudNotify.Api.Validators;
using CloudNotify.Application.Abstractions.Persistence;
using CloudNotify.Application.Idempotency;
using CloudNotify.Application.Queries;
using CloudNotify.Contracts.Notifications;
using CloudNotify.Infrastructure.Persistence.EF;
using CloudNotify.Infrastructure.Persistence.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.SqlServer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<CloudNotifyDbContext>(options => 
options.UseSqlServer(builder.Configuration.GetConnectionString("CloudNotifyDatabase")));

builder.Services.AddScoped<INotificationRepository, NotificationRepository>();

var connectionString =
    builder.Configuration.GetConnectionString("CloudNotifyDatabase")
    ?? throw new InvalidOperationException(
        "CloudNotifyDatabase connection string is missing.");

builder.Host.UseWolverine(opt =>
{

    opt.Discovery.IncludeAssembly(typeof(IdempotencyRequest).Assembly);

    // Wolverine's durable message persistence
    opt.PersistMessagesWithSqlServer(connectionString, "wolverine");

    // EF Core transaction integration
    opt.UseEntityFrameworkCoreTransactions();

    // Automatically apply transactions to eligible handlers
    opt.Policies.AutoApplyTransactions();

});

builder.Services.AddCarter();

builder.Services.AddScoped<
    IValidator<CreateNotificationRequest>,
    CreateNotificationRequestValidator>();

builder.Services.AddApiExceptionHandling();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Add your Minimal API endpoint here
app.MapGet("/api/system-status",
    async (IMessageBus bus, CancellationToken cancellationToken) =>
    {
        var result = await bus.InvokeAsync<string>(
            new GetSystemStatusQuery(),
            cancellationToken);

        return Results.Ok(result);
    });

//app.UseAuthorization();

//app.MapControllers();



app.MapCarter();

app.Run();
