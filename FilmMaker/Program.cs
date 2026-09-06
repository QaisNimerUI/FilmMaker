using System.Text.Json.Serialization;
using FilmMaker.Infrastructure;
using FilmMaker.Application.Features.Auth.Signup;
using FilmMaker.Application.Abstractions.Documents;
using FilmMaker.Application.Abstractions.Realtime;
using FilmMaker.Application.Abstractions.Storage;
using FilmMaker.API.Documents;
using FilmMaker.API.Realtime;
using FilmMaker.API.Storage;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.SignalR;
using Microsoft.OpenApi.Models;

const string ChatHubPath = "/hubs/chat";
const string CorsPolicy = "FilmMakerCors";

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Register every Application use case by convention: any concrete class named "*UseCase".
// Adding a new use case then only requires creating the class - no wiring needed here.
var applicationAssembly = typeof(SignupUseCase).Assembly;
foreach (var useCaseType in applicationAssembly.GetTypes()
    .Where(type => type is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false }
        && type.Name.EndsWith("UseCase", StringComparison.Ordinal)))
{
    builder.Services.AddScoped(useCaseType);
}

builder.Services.AddScoped<IAssetFileStorage, LocalAssetFileStorage>();
builder.Services.AddSingleton<IItineraryPdfGenerator, ItineraryPdfGenerator>();
builder.Services.AddInfrastructure(builder.Configuration);

// Real-time chat (SignalR) - a push layer on top of the REST chat endpoints.
builder.Services.AddSignalR();
builder.Services.AddSingleton<IUserIdProvider, NameIdentifierUserIdProvider>();
builder.Services.AddScoped<IChatRealtimeNotifier, SignalRChatRealtimeNotifier>();

// A browser SignalR client sends credentials, so the CORS policy needs explicit origins.
var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddPolicy(CorsPolicy, policy =>
{
    if (corsOrigins.Length > 0)
    {
        policy.WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod().AllowCredentials();
    }
}));

// WebSocket connections cannot send an Authorization header, so for the hub path the JWT is read
// from the `access_token` query-string parameter instead.
builder.Services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            if (!string.IsNullOrEmpty(accessToken)
                && context.HttpContext.Request.Path.StartsWithSegments(ChatHubPath))
            {
                context.Token = accessToken;
            }

            return Task.CompletedTask;
        }
    };
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description =
                "Enter the JWT token without writing Bearer."
        });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseCors(CorsPolicy);

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.MapHub<ChatHub>(ChatHubPath);

app.Run();
