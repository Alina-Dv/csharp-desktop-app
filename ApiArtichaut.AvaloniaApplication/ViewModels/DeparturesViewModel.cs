using System.Collections.ObjectModel;
using ApiArtichaut.AvaloniaApplication.Models;
using ApiArtichaut.AvaloniaApplication.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ApiArtichaut.AvaloniaApplication.ViewModels;

public partial class DeparturesViewModel : PageViewModelBase
{
    private readonly IHotelService _hotelService;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CheckOutCommand))]
    public partial Booking? Selected { get; set; }

    [ObservableProperty]
    public partial string SuccessMessage { get; set; } = "";
    [ObservableProperty]
    public partial DateTime? From { get; set; } = DateTime.Today;
    [ObservableProperty]
    public partial DateTime? To { get; set; } = DateTime.Today.AddDays(7);

    public ObservableCollection<Booking> Bookings { get; } = new();

    public DeparturesViewModel(IHotelService hotelService)
    {
        _hotelService = hotelService;
        _ = LoadAsync();
    }

    [RelayCommand]
    private Task LoadAsync() => RunSafeAsync(ReloadAsync);

    private async Task ReloadAsync()
    {
        if (From > To) throw new HotelException("The start date must be before the end date.");

        var all = await _hotelService.GetBookingsAsync();
        bool includesToday = (From is null || From.Value.Date <= DateTime.Today)
                             && (To is null || To.Value.Date >= DateTime.Today);
        Bookings.Clear();
        foreach (Booking b in all
                     .Where(b => !b.IsCancelled
                                 && (((From is null || b.CheckOut.Date >= From.Value.Date)
                                      && (To is null || b.CheckOut.Date <= To.Value.Date)) || (includesToday && b.CanCheckOut)))
                     .OrderBy(b => b.CheckOut))
            Bookings.Add(b);
    }

    private bool CanCheckOut() => Selected?.CanCheckOut == true;

    [RelayCommand(CanExecute = nameof(CanCheckOut))]
    private Task CheckOutAsync() => RunSafeAsync(async () =>
    {
        Booking booking = Selected!;
        SuccessMessage = "";
        await _hotelService.CheckOutAsync(booking);
        SuccessMessage = $"{booking.ClientName} (room {booking.RoomNumber}) is checked out.";
        await ReloadAsync();
    });
}
