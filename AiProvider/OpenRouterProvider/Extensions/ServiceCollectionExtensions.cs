using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenRouterProvider.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRouterProvider.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddOpenRouterServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<OpenRouterOptions>(configuration.GetSection("OpenRouterSettings"));
            services.AddSingleton<ModelsService>();
            services.AddSingleton<ChatCompletionService>();
            return services;
        }
    }
}
