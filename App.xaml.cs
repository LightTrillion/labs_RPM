using laba_9_MVVM.Data;
using laba_9_MVVM.Services;
using laba_9_MVVM.ViewModels;
using laba_9_MVVM.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace laba_9_MVVM
{
    public partial class App : Application
    {
        private ServiceProvider _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            // Сервис навигации – Singleton
            services.AddSingleton<INavigationService, NavigationService>();
            // Главная ViewModel – Singleton
            services.AddSingleton<MainWindowViewModel>();

            // Регистрация фабрики контекста БД (обязательно!)
            services.AddDbContextFactory<PhoneBookContext>(options =>
                options.UseSqlServer("Data Source=DBSrv\\gor2025;Initial Catalog=PhoneBookDB_VorobevEV_2307a1;Integrated Security=True;TrustServerCertificate=True"));

            // Остальные ViewModels – Transient
            services.AddTransient<ContactsListViewModel>();
            services.AddTransient<ContactEditViewModel>();
            services.AddTransient<AboutViewModel>();

            _serviceProvider = services.BuildServiceProvider();

            var mainViewModel = _serviceProvider.GetRequiredService<MainWindowViewModel>();
            var mainWindow = new MainWindow(mainViewModel);

            mainWindow.Loaded += (s, args) =>
            {
                mainViewModel.Initialize();
            };

            mainWindow.Show();
        }
    }
}