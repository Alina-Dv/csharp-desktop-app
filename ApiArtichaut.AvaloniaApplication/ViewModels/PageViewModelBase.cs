using ApiArtichaut.AvaloniaApplication.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ApiArtichaut.AvaloniaApplication.ViewModels;

/// <summary>Common loading state and error handling for all screens</summary>
public partial class PageViewModelBase : ViewModelBase
{
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _errorMessage = "";

    public event Action<string>? SessionExpired;

    protected async Task RunSafeAsync(Func<Task> action)
    {
        IsBusy = true;
        ErrorMessage = "";
        try
        {
            await action();
        }
        catch (HotelException e)
        {
            ErrorMessage = e.Message;
            if (e.SessionExpired) SessionExpired?.Invoke(e.Message);
        }
        catch (Exception e)
        {
            //show the problem instead of closing the app
            ErrorMessage = "Something went wrong: " + e.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
