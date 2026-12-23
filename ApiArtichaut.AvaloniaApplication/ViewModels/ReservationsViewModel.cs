using System.Collections.ObjectModel;
using ApiArtichaut.AvaloniaApplication.Models;
using ApiArtichaut.AvaloniaApplication.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ApiArtichaut.AvaloniaApplication.ViewModels;

public partial class ReservationsViewModel : PageViewModelBase
{
    private readonly IHotelService _hotelService;

    [ObservableProperty] private DateTime? _from;
    [ObservableProperty] private DateTime? _to;
    [ObservableProperty] private string _client = "";
    [ObservableProperty] private string _summary = "";

    public ObservableCollection<Booking> Bookings { get; } = new();

    public ReservationsViewModel(IHotelService hotelService)
    {
        _hotelService = hotelService;
        _ = SearchAsync();
    }

    [RelayCommand]
    private Task SearchAsync() => RunSafeAsync(async () =>
    {
        Bookings.Clear();
        Summary = "";
        if (From > To) throw new HotelException("The start date must be before the end date.");

        foreach (Booking b in await _hotelService.GetBookingsAsync(From, To, Client))
            Bookings.Add(b);
        Summary = Bookings.Count == 0 ? "No reservation found." : $"{Bookings.Count} reservation(s)";
    });

    [RelayCommand]
    private Task ClearAsync()
    {
        From = To = null;
        Client = "";
        return SearchAsync();
    }
}
