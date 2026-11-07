using System;
using System.Windows.Forms;
using EveOPreview.Configuration.Implementation;
using EveOPreview.Configuration.Interface;
using EveOPreview.Core.Configuration.Interface;
using EveOPreview.Presenters.Implementation;
using EveOPreview.Services.Implementation;
using EveOPreview.Services.Interface;
using EveOPreview.View.Implementation;
using EveOPreview.View.Interface;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace EveOPreview
{
    public class Program
    {
        private const string MUTEX_NAME = "EVE-O Preview Single Instance Mutex";

        /// <summary>The main entry point for the application.</summary>
        [STAThread]
        static void Main()
        {
            InitializeWinForms();
            ExceptionHandler handler = new ExceptionHandler();
            handler.SetupExceptionHandlers();
            
            var host = CreateHostBuilder([]).Build();
            var app = host.Services.GetRequiredService<MainFormPresenter>();

            app.Run();
        }
        
        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureServices((context, services) =>
                {
                    // Register WPF components
                    services.AddSingleton<MainFormPresenter>();

                    // Singleton registration is used for services
                    // Low-level services
                    services.AddSingleton<IWindowManager, WindowManager>();
                    services.AddSingleton<IProcessMonitor, ProcessMonitor>();
                    services.AddScoped<IMainFormView, MainForm>();

                    // Configuration services
                    services.AddScoped<IStorage, ConfigurationStorage>();
                    services.AddScoped<IThumbnailConfiguration, ThumbnailConfiguration>();
                    
                    // Application services
                    services.AddScoped<IThumbnailManager, ThumbnailManager>();
                    services.AddScoped<IThumbnailViewFactory, ThumbnailViewFactory>();
                    services.AddScoped<IThumbnailDescription, ThumbnailDescription>();
                });

        private static void InitializeWinForms()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
        }
    }
}