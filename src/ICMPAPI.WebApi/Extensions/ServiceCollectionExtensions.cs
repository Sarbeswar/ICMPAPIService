using Confluent.Kafka;
using ICMPAPI.Application.Interfaces;
using ICMPAPI.Application.Services;
using ICMPAPI.Application.Validators;
using ICMPAPI.Domain.Interfaces;
using ICMPAPI.Infrastructure;
using ICMPAPI.Infrastructure.Authentication;
using ICMPAPI.Infrastructure.Kafka;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace ICMPAPI.WebApi.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IDocumentService, DocumentService>();
        services.AddScoped<IRequestIdGenerator, RequestIdGenerator>();
        services.AddScoped<IKafkaProducer, KafkaProducer>();
        services.AddScoped<FluentValidation.IValidator<ICMPAPI.Application.DTOs.DocumentUploadRequest>, DocumentUploadRequestValidator>();
        return services;
    }

    public static IServiceCollection AddKafka(this IServiceCollection services, IConfiguration configuration)
    {
        var kafkaOptions = configuration.GetSection(KafkaOptions.SectionName).Get<KafkaOptions>()
            ?? throw new InvalidOperationException("Kafka settings are missing.");

        services.AddSingleton<IProducer<string, string>>(_ =>
        {
            var config = new ProducerConfig { BootstrapServers = kafkaOptions.BootstrapServers };
            return new ProducerBuilder<string, string>(config).Build();
        });

        return services;
    }

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
            ?? throw new InvalidOperationException("Jwt settings are missing.");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey))
                };
            });

        services.AddAuthorization();
        return services;
    }
}
