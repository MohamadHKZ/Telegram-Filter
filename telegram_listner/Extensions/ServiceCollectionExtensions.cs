using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using telegram_listner.Services;
using telegram_listner.Services.Models;

namespace telegram_listner.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddTelegramListnerServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<TelegramListnerServiceOptions>(configuration.GetSection("TelegramListnerServiceSettings"));
            services.AddSingleton<LoginService>();
            services.AddSingleton<ChatsService>();
            services.AddSingleton<MessagesService>();
            services.AddSingleton<UpdatesService>();
            return services;
        }
    }
}
