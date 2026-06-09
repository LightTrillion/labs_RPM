// C:\Users\Vorobevev\Source\Repos\labs_RPM\App.xaml.cs
using laba_9_MVVM.Data;
using laba_9_MVVM.Services;
using laba_9_MVVM.ViewModels;
using laba_9_MVVM.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace laba_9_MVVM;

public partial class App : Application
{
    private ServiceProvider _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();

        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<MainWindowViewModel>();

        // Регистрация фабрики контекста (вместо прямого AddDbContext)
        services.AddDbContextFactory<PhoneBookContext>(options =>
            options.UseSqlServer("Data Source=DBSrv\\gor2025;Initial Catalog=PhoneBookDB_VorobevEV_2307a1;Integrated Security=True;TrustServerCertificate=True"));

        services.AddTransient<ContactsListViewModel>();
        services.AddTransient<ContactEditViewModel>();
        services.AddTransient<AboutViewModel>();

        _serviceProvider = services.BuildServiceProvider();

        var mainViewModel = _serviceProvider.GetRequiredService<MainWindowViewModel>();
        var mainWindow = new MainWindow(mainViewModel);

        mainWindow.Loaded += (s, args) => mainViewModel.Initialize();
        mainWindow.Show();
    }
}