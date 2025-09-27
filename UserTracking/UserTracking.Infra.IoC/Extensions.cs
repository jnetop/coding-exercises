using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using UserTracking.Behavior.Abstractions.Repositories;
using UserTracking.Behavior.Abstractions.Streaming;
using UserTracking.Behavior.Models;
using UserTracking.Behavior.Services;
using UserTracking.Behavior.Services.Interfaces;
using UserTracking.Infra.Repositories.InMemory;
using UserTracking.Infra.Streaming.Kafka;
using UserTracking.Infra.Streaming.Kafka.Configuration;

namespace UserTracking.Infra.IoC
{
    public static class Extensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
            => services.AddScoped<IUserActivityService, UserActivityService>();

        public static IServiceCollection AddInfraServices(this IServiceCollection services)
            => services
                .AddScoped<IStreamCreator, KafkaTopicCreator>()
                .AddScoped<IStreamProducer, KafkaProducer>()
                .AddScoped<IStreamConsumer, KafkaConsumer>()
                .AddSingleton<IRepository<UserActivity>, InMemoryRepository>();

        public static IServiceCollection AddEnvConfigurations(this IServiceCollection services, IConfiguration config)
            => services.AddSingleton(config.GetSection(nameof(KafkaConfiguration)).Get<KafkaConfiguration>());

        public static void AddLogging(this IHostApplicationBuilder builder)
        {
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();
        }
    }
}
