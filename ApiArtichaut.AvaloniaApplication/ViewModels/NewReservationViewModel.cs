using System.Collections.ObjectModel;
using System.Globalization;
using ApiArtichaut.AvaloniaApplication.Models;
using ApiArtichaut.AvaloniaApplication.Services;
using ApiArtichaut.Client.Dtos;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ApiArtichaut.AvaloniaApplication.ViewModels;

public partial class NewReservationViewModel : PageViewModelBase
{
    private readonly IHotelService _hotelService;

    [ObservableProperty] private string _firstName = "";
    [ObservableProperty] private string _lastName = "";
    [ObservableProperty] private string _email = "";
    [ObservableProperty] private string _birthdate = "";
    [ObservableProperty] private DateTime? _startDate = DateTime.Today;
    [ObservableProperty] private DateTime? _endDate = DateTime.Today.AddDays(1);
    [ObservableProperty] private int _guestCount = 1;
    [ObservableProperty] private RoomType? _selectedType;
    [ObservableProperty] private string _successMessage = "";

    public ObservableCollection<RoomType> RoomTypes { get; } = new();
    public int[] GuestCounts { get; } = [1, 2, 3];

    public NewReservationViewModel(IHotelService hotelService)
    {
        _hotelService = hotelService;
        _ = LoadTypesAsync();
    }

    [RelayCommand]
    private Task LoadTypesAsync() => RunSafeAsync(async () =>
    {
        var types = await _hotelService.GetRoomTypesAsync();
        RoomTypes.Clear();
        foreach (RoomType type in types) RoomTypes.Add(type);
        SelectedType = RoomTypes.FirstOrDefault();
    });

    [RelayCommand]
    private Task CreateAsync() => RunSafeAsync(async () =>
    {
        SuccessMessage = "";
        if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName))
            throw new HotelException("Enter the first name and last name.");
        if (!Email.Contains('@'))
            throw new HotelException("Enter a valid email address.");
        if (!DateOnly.TryParseExact(Birthdate.Trim(), "d/M/yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateOnly birth) || birth >= DateOnly.FromDateTime(DateTime.Today))
            throw new HotelException("Enter the birthdate as dd/mm/yyyy, for example 16/05/1990.");
        if (StartDate is not { } start || EndDate is not { } end || end.Date <= start.Date)
            throw new HotelException("The departure date must be after the arrival date.");
        if (start.Date < DateTime.Today)
            throw new HotelException("The arrival date cannot be in the past.");
        if (SelectedType is null)
            throw new HotelException("Choose a room type.");

        Booking booking = await _hotelService.CreateBookingAsync(new BookingRequestDto
        {
            FirstName = FirstName.Trim(),
            LastName = LastName.Trim(),
            Email = Email.Trim(),
            Birthdate = birth,
            StartDate = DateOnly.FromDateTime(start),
            EndDate = DateOnly.FromDateTime(end),
            GuestCount = GuestCount,
            RoomTypeId = SelectedType.Id
        });

        SuccessMessage = $"Reservation #{booking.Id} created: room {booking.RoomNumber}, {booking.Price:0.00} €.";
        FirstName = LastName = Email = Birthdate = ""; 
    });
}
