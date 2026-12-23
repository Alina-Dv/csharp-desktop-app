using System.Collections.ObjectModel;
using ApiArtichaut.AvaloniaApplication.Models;
using ApiArtichaut.AvaloniaApplication.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ApiArtichaut.AvaloniaApplication.ViewModels;

public partial class ArrivalsViewModel : PageViewModelBase
{
    private readonly IHotelService _hotelService;

    // makes a property notify the screen when its value changes
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CheckInCommand))]
    public partial Booking? Selected { get; set; }

    [ObservableProperty]
    public partial string SuccessMessage { get; set; } = "";
    [ObservableProperty]
    public partial DateTime? From { get; set; } = DateTime.Today;
    [ObservableProperty]
    public partial DateTime? To { get; set; } = DateTime.Today.AddDays(7);

    public ObservableCollection<Booking> Bookings { get; } = new();

    public ArrivalsViewModel(IHotelService hotelService)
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
                                 && (((From is null || b.CheckIn.Date >= From.Value.Date)
                                      && (To is null || b.CheckIn.Date <= To.Value.Date)) || (includesToday && b.CanCheckIn)))
                     .OrderBy(b => b.CheckIn))
            Bookings.Add(b);
    }

    private bool CanCheckIn() => Selected?.CanCheckIn == true;

    [RelayCommand(CanExecute = nameof(CanCheckIn))]
    private Task CheckInAsync() => RunSafeAsync(async () =>
    {
        Booking booking = Selected!;
        SuccessMessage = "";
        await _hotelService.CheckInAsync(booking);
        SuccessMessage = $"{booking.ClientName} (room {booking.RoomNumber}) is checked in.";
        await ReloadAsync();
    });
}
