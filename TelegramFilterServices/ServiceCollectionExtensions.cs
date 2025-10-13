using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TelegramFilterServices
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddTelegramFilterServices(this IServiceCollection services)
        {
            services.AddTransient<ForwardFilteredMessagesService>();
            return services;
        }
    }
}
