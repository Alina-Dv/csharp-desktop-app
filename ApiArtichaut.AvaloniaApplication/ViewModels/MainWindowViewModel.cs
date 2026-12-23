using ApiArtichaut.AvaloniaApplication.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;

namespace ApiArtichaut.AvaloniaApplication.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IServiceProvider _services;
    private readonly IHotelService _hotelService;

    [ObservableProperty]
    public partial ViewModelBase? CurrentPage { get; set; }

    [ObservableProperty]
    public partial NavigationItem? SelectedMenuItem { get; set; }

    [ObservableProperty]
    public partial bool IsLoggedIn { get; set; }

    public IReadOnlyList<NavigationItem> MenuItems { get; }

    public MainWindowViewModel(IServiceProvider services, IHotelService hotelService)
    {
        _services = services;
        _hotelService = hotelService;
        MenuItems =
        [
            new("Dashboard", () => services.GetRequiredService<DashboardViewModel>()),
            new("Arrivals", () => services.GetRequiredService<ArrivalsViewModel>()),
            new("Departures", () => services.GetRequiredService<DeparturesViewModel>()),
            new("Reservations", () => services.GetRequiredService<ReservationsViewModel>()),
            new("Rooms", () => services.GetRequiredService<RoomsViewModel>()),
            new("New reservation", () => services.GetRequiredService<NewReservationViewModel>())
        ];
        ShowLogin("");
    }

    partial void OnSelectedMenuItemChanged(NavigationItem? value)
    {
        if (value is null) return;

        PageViewModelBase page = value.CreateViewModel();
        page.SessionExpired += message =>
        {
            if (IsLoggedIn) ShowLogin(message);
        };
        CurrentPage = page;
    }

    private void ShowLogin(string message)
    {
        _hotelService.Logout();
        IsLoggedIn = false;
        SelectedMenuItem = null;

        LoginViewModel login = _services.GetRequiredService<LoginViewModel>();
        login.ErrorMessage = message;
        login.LoggedIn += () =>
        {
            IsLoggedIn = true;
            SelectedMenuItem = MenuItems[0];
        };
        CurrentPage = login;
    }

    [RelayCommand]
    private void Logout() => ShowLogin("");
}
