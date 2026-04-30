using Caliburn.Micro;
using daily_task.Application;
using daily_task.Infrastructure;
using daily_task.Infrastructure.Extensions;
using daily_task.Infrastructure.Migrations;
using daily_task.UI.Infrastructure;
using daily_task.UI.ViewModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System.IO;
using System.Windows;
using ToastNotifications;
using ToastNotifications.Lifetime;
using ToastNotifications.Position;

namespace daily_task.UI
{
    public class Bootstrapper : BootstrapperBase
    {
        private IServiceProvider _serviceProvider;
        private IConfiguration _configuration;

        public Bootstrapper()
        {
            _configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

            Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(_configuration)
            .CreateLogger();

            Log.Information("Application daily-task starting");
            Initialize();
        }

        protected override void Configure()
        {
            var services = new ServiceCollection();

            // Registro de Serviços
            services.AddApplication(_configuration);
            services.AddInfrastructure(_configuration);
            // Registro de ViewModels e Infra do Caliburn
            services.AddTransient<ShellViewModel>();
            services.AddTransient<IndexViewModel>();
            services.AddTransient<CreateTaskViewModel>();
            services.AddTransient<EditTaskViewModel>();
            services.AddTransient<RewardViewModel>();
            services.AddTransient<CreateRewardViewModel>();
            services.AddTransient<EditRewardViewModel>();
            services.AddTransient<ProfileViewModel>();
            services.AddTransient<EditProfileViewModel>();
            services.AddSingleton<IWindowManager, WindowManager>();
            services.AddSingleton<IEventAggregator, EventAggregator>();

            // Registro do Notifier para exibir notificações
            services.AddSingleton<Notifier>(sp =>
            {
                return new Notifier(cfg =>
                {
                    cfg.PositionProvider = new WindowPositionProvider(
                        parentWindow: System.Windows.Application.Current.MainWindow,
                        corner: Corner.TopRight,
                        offsetX: 10,
                        offsetY: 10);

                    cfg.LifetimeSupervisor = new TimeAndCountBasedLifetimeSupervisor(
                        notificationLifetime: TimeSpan.FromSeconds(5),
                        maximumNotificationCount: MaximumNotificationCount.FromCount(5));

                    cfg.Dispatcher = System.Windows.Application.Current.Dispatcher;
                });
            });

            // Registra instâncias necessárias para o MigrateDatabase
            services.AddSingleton<IConfiguration>(_configuration);

            _serviceProvider = services.BuildServiceProvider();
            DependencyResolver.SetServiceProvider(_serviceProvider);
        }

        protected override void OnExit(object sender, EventArgs e)
        {
            Log.Information("Application DailyTask shutting down");
            Log.CloseAndFlush();
            base.OnExit(sender, e);
        }

        protected override void OnUnhandledException(object sender,
            System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            Log.Fatal(e.Exception, "Unhandled exception in UI");
            e.Handled = true;
            MessageBox.Show(
                $"Unexpected error:\n\n{e.Exception.Message}",
                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        protected override void OnStartup(object sender, StartupEventArgs e)
        {
            MigrateDatabase();
            DisplayRootViewForAsync<ShellViewModel>();
        }

        private void MigrateDatabase()
        {
            var configuration = _serviceProvider.GetRequiredService<IConfiguration>();
            if (configuration.IsUnitTestEnviroment()) return;

            DatabaseMigration.Migrate(
                configuration.DatabaseType(),
                configuration.ConnetionString(),
                _serviceProvider);
        }

        protected override object GetInstance(Type service, string key) =>
            key == null ? _serviceProvider.GetRequiredService(service) : _serviceProvider.GetRequiredKeyedService(service, key);

        protected override IEnumerable<object> GetAllInstances(Type service) =>
            _serviceProvider.GetServices(service);

        protected override void BuildUp(object instance)
        { }
    }
}