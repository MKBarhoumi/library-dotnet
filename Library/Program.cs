using Library.Endpoints;
using Library.Middleware;
using Library.Services;
using Library.Stores;

var builder = WebApplication.CreateBuilder(args);

// Problem Details and exception handling
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

// Add services to the container.
builder.Services.AddControllers();

// Built-in validation for Minimal APIs
builder.Services.AddValidation();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Stores: shared application data
builder.Services.AddSingleton<BookStore>();
builder.Services.AddSingleton<MemberStore>();
builder.Services.AddSingleton<LoanStore>();

// Services: scoped per HTTP request
builder.Services.AddScoped<BookService>();
builder.Services.AddScoped<MemberService>();
builder.Services.AddScoped<LoanService>();

var app = builder.Build();

// Correlation ID
app.UseMiddleware<CorrelationIdMiddleware>();

// Central exception handling
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// API endpoints
app.MapBookEndpoints();
app.MapMemberEndpoints();
app.MapLoanEndpoints();

//app.UseHttpsRedirection();
//app.UseAuthorization();
//app.MapControllers();

app.Run();

// Required by WebApplicationFactory in the test project
public partial class Program { }
