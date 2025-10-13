using AiProviderContracts.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenRouterProvider.Extensions;
using OpenRouterProvider.Services;
using telegram_listner.Extensions;
using TelegramFilterServices;
using TelegramFilterUI.Forms;
namespace TelegramFilterUI
{
    internal static class Program
    {
        internal static IHost? host;
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            host = Host.CreateDefaultBuilder().ConfigureAppConfiguration((context, config) =>
           {
               config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
               config.AddEnvironmentVariables();
           }).ConfigureServices((context, services) =>
           {
               services.AddOpenRouterServices(context.Configuration);
               services.AddTelegramListnerServices(context.Configuration);
               services.AddTelegramFilterServices();
               services.AddScoped<IAiProvider, OpenRouterProvider.OpenRouterProvider>();
               services.AddTransient<LoginForm>();
           }).Build();

            ApplicationConfiguration.Initialize();
            Application.Run(host.Services.GetRequiredService<LoginForm>());
        }
    }
}