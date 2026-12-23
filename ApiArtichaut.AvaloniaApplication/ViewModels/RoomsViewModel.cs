using System.Collections.ObjectModel;
using ApiArtichaut.AvaloniaApplication.Models;
using ApiArtichaut.AvaloniaApplication.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ApiArtichaut.AvaloniaApplication.ViewModels;

public partial class RoomsViewModel : PageViewModelBase
{
    private readonly IHotelService _hotelService;
    private List<Room> _allRooms = new();

    [ObservableProperty] private bool _onlyFree;
    [ObservableProperty] private string _summary = "";

    public ObservableCollection<Room> Rooms { get; } = new();

    public RoomsViewModel(IHotelService hotelService)
    {
        _hotelService = hotelService;
        _ = LoadAsync();
    }

    partial void OnOnlyFreeChanged(bool value) => ApplyFilter();

    [RelayCommand]
    private Task LoadAsync() => RunSafeAsync(async () =>
    {
        _allRooms = await _hotelService.GetRoomsAsync();
        Summary = $"{_allRooms.Count(r => r.IsFree)} free / {_allRooms.Count(r => r.IsOccupied)} occupied";
        ApplyFilter();
    });

    private void ApplyFilter()
    {
        Rooms.Clear();
        foreach (Room room in _allRooms.Where(r => !OnlyFree || r.IsFree))
            Rooms.Add(room);
    }
}
