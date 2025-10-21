using AutoMapper;
using ETL.Mapping;
using Microsoft.Extensions.DependencyInjection;

namespace ETL.Configurations;

public static class ConfigureMapping
{
    public static IServiceCollection AddMapping(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<TripMappingProfile>();
        });
        return services;
    }
}