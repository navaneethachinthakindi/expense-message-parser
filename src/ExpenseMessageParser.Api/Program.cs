using ExpenseMessageParser.Application;
using ExpenseMessageParser.Domain.Tax;
using ExpenseMessageParser.Domain.Tokenizing;
using ExpenseMessageParser.Domain.Validation;
using Microsoft.Extensions.Options;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Every ILogger<T> call in the app (MessageParsingService included) flows through
// whatever sinks/levels are configured under the "Serilog" section in appsettings.
builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services));

const string ClientCorsPolicy = "ClientCorsPolicy";
var clientOrigins = builder.Configuration.GetSection("ClientOrigins").Get<string[]>()
    ?? new[] { "http://localhost:5173" };

builder.Services.AddCors(options =>
{
    options.AddPolicy(ClientCorsPolicy, policy =>
        policy.WithOrigins(clientOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.Configure<TaxSettings>(builder.Configuration.GetSection(TaxSettings.SectionName));

// Composition root: every stage of the parsing pipeline is registered behind its interface.
// Adding a new failure condition is a new IValidationRule registration, nothing else changes.
builder.Services.AddSingleton<ITagTokenizer, TagTokenizer>();
builder.Services.AddSingleton<IValidationRule, MissingTotalRule>();
builder.Services.AddSingleton<ITaxCalculator>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<TaxSettings>>().Value;
    return new PercentageTaxCalculator(settings.Rate);
});
builder.Services.AddScoped<IMessageParsingService, MessageParsingService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// One structured line per request (method, path, status, elapsed) — never headers or
// bodies, since the request body is the raw email text and may hold personal/financial details.
app.UseSerilogRequestLogging();

app.UseCors(ClientCorsPolicy);
app.MapControllers();

app.Run();

// Exposed so the test project's WebApplicationFactory<Program> can reference the entry point.
public partial class Program;
