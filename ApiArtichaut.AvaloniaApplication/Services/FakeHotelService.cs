using ApiArtichaut.AvaloniaApplication.Models;
using ApiArtichaut.Client.Dtos;

namespace ApiArtichaut.AvaloniaApplication.Services;

/// <summary>Data kept in memory</summary>
public class FakeHotelService : IHotelService
{
    private readonly List<RoomType> _types = [new(1, "Standard"), new(2, "Luxe"), new(3, "Suite")];
    private readonly List<Booking> _bookings;

    public FakeHotelService()
    {
        DateTime today = DateTime.Today;
        Booking Make(int id, string name, int room, int start, int end, string status = BookingStatus.Reserved) => new()
        {
            Id = id, ClientName = name, RoomId = room, RoomNumber = (100 + room).ToString(),
            CheckIn = today.AddDays(start), CheckOut = today.AddDays(end), Status = status, Price = 90 * (end - start)
        };

        _bookings =
        [
            Make(1, "Marie Dupont", 1, 0, 2),
            Make(2, "Paul Martin", 2, -2, 0, BookingStatus.CheckedIn),
            Make(3, "Lina Moreau", 3, -1, 3, BookingStatus.CheckedIn),
            Make(4, "Hugo Bernard", 4, 2, 5)
        ];
    }

    public Task LoginAsync(string email, string password) =>
        string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)
            ? throw new HotelException("Enter your email and password.")
            : Task.CompletedTask;

    public void Logout() { }

    public Task<List<Room>> GetRoomsAsync() => Task.FromResult(Enumerable.Range(1, 6).Select(i => new Room
    {
        Number = (100 + i).ToString(),
        Type = _types[(i - 1) % 3].Name,
        Capacity = 1 + (i - 1) % 3,
        Price = 90,
        IsOccupied = _bookings.Any(b => b.RoomId == i && b.OccupiesRoomToday)
    }).ToList());

    public Task<List<RoomType>> GetRoomTypesAsync() => Task.FromResult(_types);

    public Task<List<Booking>> GetBookingsAsync(DateTime? from = null, DateTime? to = null, string? client = null) =>
        Task.FromResult(BookingFilter.Apply(_bookings, from, to, client));

    public Task<Booking> CreateBookingAsync(BookingRequestDto request)
    {
        var booking = new Booking
        {
            Id = _bookings.Count + 1,
            ClientName = $"{request.FirstName} {request.LastName}",
            RoomId = 5, RoomNumber = "105",
            CheckIn = request.StartDate.ToDateTime(TimeOnly.MinValue),
            CheckOut = request.EndDate.ToDateTime(TimeOnly.MinValue),
            Price = 90 * (request.EndDate.DayNumber - request.StartDate.DayNumber)
        };
        _bookings.Add(booking);
        return Task.FromResult(booking);
    }

    public Task CheckInAsync(Booking booking)
    {
        booking.Status = BookingStatus.CheckedIn;
        return Task.CompletedTask;
    }

    public Task CheckOutAsync(Booking booking)
    {
        booking.Status = BookingStatus.CheckedOut;
        return Task.CompletedTask;
    }
}
