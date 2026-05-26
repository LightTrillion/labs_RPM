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

            // Настройка DI-контейнера
            var services = new ServiceCollection();

            // Сервис навигации – один на всё приложение (Singleton)
            services.AddSingleton<INavigationService, NavigationService>();
            // Главная ViewModel – единственный экземпляр, контролирует Shell (Singleton)
            services.AddSingleton<MainWindowViewModel>();

            services.AddTransient<PhoneBookContext>();

            // services.AddDbContext<PhoneBookContext>(options =>
            //    options.UseSqlServer("Data Source=DBSrv\\gor2025;Initial Catalog=PhoneBookDB_VorobevEV_2307a1;Integrated Security=True;TrustServerCertificate=True"));

            // Остальные ViewModels создаются каждый раз при навигации (Transient)
            services.AddTransient<ContactsListViewModel>();
            services.AddTransient<AboutViewModel>();

            _serviceProvider = services.BuildServiceProvider();

            // Получаем ShellViewModel
            var mainViewModel = _serviceProvider.GetRequiredService<MainWindowViewModel>();
            var mainWindow = new MainWindow(mainViewModel);

            // После загрузки окна выполняем начальную навигацию
            mainWindow.Loaded += (s, args) =>
            {
                mainViewModel.Initialize();
            };

            mainWindow.Show();
        }
    }
}