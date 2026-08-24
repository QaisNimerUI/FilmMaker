using FilmMaker.Infrastructure;
using FilmMaker.Application.Features.Auth.CurrentUser;
using FilmMaker.Application.Features.Auth.Login;
using FilmMaker.Application.Features.Auth.Signup;
using FilmMaker.Application.Features.Lookups.Countries.Create;
using FilmMaker.Application.Features.Lookups.Countries.Deactivate;
using FilmMaker.Application.Features.Lookups.Countries.GetAll;
using FilmMaker.Application.Features.Lookups.Countries.GetById;
using FilmMaker.Application.Features.Lookups.Countries.Update;
using FilmMaker.Application.Features.Profiles.Admin.Create;
using FilmMaker.Application.Features.Profiles.Admin.Update;
using FilmMaker.Application.Features.Profiles.GetMyProfile;
using FilmMaker.Application.Features.Profiles.LocationManagers.Create;
using FilmMaker.Application.Features.Profiles.LocationManagers.Update;
using FilmMaker.Application.Features.Profiles.LocationOwners.Create;
using FilmMaker.Application.Features.Profiles.LocationOwners.Update;
using FilmMaker.Application.Features.Profiles.ProductionCompanies.Create;
using FilmMaker.Application.Features.Profiles.ProductionCompanies.Update;
using FilmMaker.Application.Features.Profiles.ServiceProviders.Create;
using FilmMaker.Application.Features.Profiles.ServiceProviders.Update;
using FilmMaker.Application.Features.VerificationRequests.Submit;
using FilmMaker.Application.Abstractions.Storage;
using FilmMaker.API.Storage;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddScoped<SignupUseCase>();
builder.Services.AddScoped<LoginUseCase>();
builder.Services.AddScoped<GetCurrentUserUseCase>();
builder.Services.AddScoped<GetCountriesUseCase>();
builder.Services.AddScoped<GetCountryByIdUseCase>();
builder.Services.AddScoped<CreateCountryUseCase>();
builder.Services.AddScoped<UpdateCountryUseCase>();
builder.Services.AddScoped<DeactivateCountryUseCase>();
builder.Services.AddScoped<CreateAdminProfileUseCase>();
builder.Services.AddScoped<CreateLocationManagerProfileUseCase>();
builder.Services.AddScoped<CreateLocationOwnerProfileUseCase>();
builder.Services.AddScoped<CreateProductionCompanyProfileUseCase>();
builder.Services.AddScoped<CreateServiceProviderProfileUseCase>();
builder.Services.AddScoped<GetMyProfileUseCase>();
builder.Services.AddScoped<UpdateAdminProfileUseCase>();
builder.Services.AddScoped<UpdateLocationManagerProfileUseCase>();
builder.Services.AddScoped<UpdateLocationOwnerProfileUseCase>();
builder.Services.AddScoped<UpdateProductionCompanyProfileUseCase>();
builder.Services.AddScoped<UpdateServiceProviderProfileUseCase>();
builder.Services.AddScoped<SubmitVerificationRequestUseCase>();
builder.Services.AddScoped<IAssetFileStorage, LocalAssetFileStorage>();
builder.Services.AddInfrastructure(builder.Configuration);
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

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
