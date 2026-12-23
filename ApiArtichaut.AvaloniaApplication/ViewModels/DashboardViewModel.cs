using System.Collections.ObjectModel;
using ApiArtichaut.AvaloniaApplication.Models;
using ApiArtichaut.AvaloniaApplication.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ApiArtichaut.AvaloniaApplication.ViewModels;

public partial class DashboardViewModel : PageViewModelBase
{
    private readonly IHotelService _hotelService;
    private List<Booking> _week = new();

    [ObservableProperty] private int _arrivalsToday;
    [ObservableProperty] private int _departuresToday;
    [ObservableProperty] private int _occupiedRooms;
    [ObservableProperty] private int _bookingsThisWeek;
    [ObservableProperty] private bool _todayOnly;

    public ObservableCollection<Booking> Bookings { get; } = new();

    public DashboardViewModel(IHotelService hotelService)
    {
        _hotelService = hotelService;
        _ = LoadAsync();
    }

    partial void OnTodayOnlyChanged(bool value) => ApplyFilter();

    [RelayCommand]
    private Task LoadAsync() => RunSafeAsync(async () =>
    {
        DateTime today = DateTime.Today;
        var rooms = await _hotelService.GetRoomsAsync();
        var bookings = await _hotelService.GetBookingsAsync(today, today.AddDays(6));
        _week = bookings.Where(b => !b.IsCancelled).ToList();

        OccupiedRooms = rooms.Count(r => r.IsOccupied);
        BookingsThisWeek = _week.Count;
        ArrivalsToday = _week.Count(b => b.CheckIn.Date == today);
        DeparturesToday = _week.Count(b => b.CheckOut.Date == today);
        ApplyFilter();
    });

    private void ApplyFilter()
    {
        DateTime today = DateTime.Today;
        Bookings.Clear();
        foreach (Booking b in _week.Where(b => !TodayOnly || (b.CheckIn.Date <= today && b.CheckOut.Date >= today)))
            Bookings.Add(b);
    }
}
