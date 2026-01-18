
using UserManagementApi.Middleware;
using UserManagementApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Our in-memory repository for demo
builder.Services.AddSingleton<IUsersRepository, UsersRepository>();

// Add controllers
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Keep default model validation behavior (400 on invalid model)
        // but you can customize here if needed.
    });

var app = builder.Build();

// Use built-in request logging to console
app.Logger.LogInformation("User Management API starting...");

// Enable Swagger in Development (or keep always-on for demo)
app.UseSwagger();
app.UseSwaggerUI();

// (Optional) Custom request logging middleware - shows pipeline in action
app.UseMiddleware<RequestLoggingMiddleware>();

// Our simple API key auth middleware (checks header x-api-key)
app.UseMiddleware<ApiKeyAuthMiddleware>();

app.MapControllers();

// Health endpoint (simple)
app.MapGet("/health", () => Results.Json(new { status = "ok" }));

app.Run();
