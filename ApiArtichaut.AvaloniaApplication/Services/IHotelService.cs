using ApiArtichaut.AvaloniaApplication.Models;
using ApiArtichaut.Client.Dtos;

namespace ApiArtichaut.AvaloniaApplication.Services;

/// <summary>Everything the screens need. Errors are thrown as <see cref="HotelException"/>.</summary>
public interface IHotelService
{
    Task LoginAsync(string email, string password);
    void Logout();
    Task<List<Room>> GetRoomsAsync();
    Task<List<RoomType>> GetRoomTypesAsync();

    /// <summary>Bookings touching the period (both days included)</summary>
    Task<List<Booking>> GetBookingsAsync(DateTime? from = null, DateTime? to = null, string? client = null);

    Task<Booking> CreateBookingAsync(BookingRequestDto request);
    Task CheckInAsync(Booking booking);
    Task CheckOutAsync(Booking booking);
}

public class HotelException(string message, bool sessionExpired = false) : Exception(message)
{
    public bool SessionExpired { get; } = sessionExpired;
}

public static class BookingFilter
{
    public static List<Booking> Apply(IEnumerable<Booking> bookings, DateTime? from, DateTime? to, string? client) =>
        bookings
            .Where(b => from is null || b.CheckOut.Date >= from.Value.Date)
            .Where(b => to is null || b.CheckIn.Date <= to.Value.Date)
            .Where(b => string.IsNullOrWhiteSpace(client)
                        || b.ClientName.Contains(client.Trim(), StringComparison.CurrentCultureIgnoreCase))
            .OrderBy(b => b.CheckIn)
            .ToList();
}