using ApiArtichaut.AvaloniaApplication.ViewModels;
using ApiArtichaut.AvaloniaApplication.Views;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using ApiArtichaut.AvaloniaApplication.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ApiArtichaut.AvaloniaApplication;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            IServiceProvider services = ConfigureServices();
            desktop.MainWindow = new MainWindow
            {
                DataContext = services.GetRequiredService<MainWindowViewModel>()
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    // dependency injection
    private static IServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();
        ApiSettings settings = ApiSettings.Load();

        // One shared service which keeps the login token
        if (settings.UseFakeData)
            services.AddSingleton<IHotelService, FakeHotelService>();
        else
            services.AddSingleton<IHotelService>(_ => new ApiHotelService(settings));

        services.AddSingleton<MainWindowViewModel>();

        // a new page each time, data is reloaded
        services.AddTransient<LoginViewModel>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<ArrivalsViewModel>();
        services.AddTransient<DeparturesViewModel>();
        services.AddTransient<ReservationsViewModel>();
        services.AddTransient<RoomsViewModel>();
        services.AddTransient<NewReservationViewModel>();

        return services.BuildServiceProvider();
    }
}