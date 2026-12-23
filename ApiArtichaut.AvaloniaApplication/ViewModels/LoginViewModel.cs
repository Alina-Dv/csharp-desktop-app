using ApiArtichaut.AvaloniaApplication.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ApiArtichaut.AvaloniaApplication.ViewModels;

public partial class LoginViewModel(IHotelService hotelService) : PageViewModelBase
{
    public event Action? LoggedIn;

    [ObservableProperty]
    public partial string Email { get; set; } = "";
    [ObservableProperty]
    public partial string Password { get; set; } = "";

    [RelayCommand]
    private Task LoginAsync() => RunSafeAsync(async () =>
    {
        try
        {
            await hotelService.LoginAsync(Email.Trim(), Password);
        }
        finally
        {
            Password = ""; // to never keep the password
        }
        LoggedIn?.Invoke();
    });
}