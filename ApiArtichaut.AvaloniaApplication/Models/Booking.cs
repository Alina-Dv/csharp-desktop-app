namespace ApiArtichaut.AvaloniaApplication.Models;

/// <summary>A reservation as shown on screen.</summary>
public class Booking
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string ClientName { get; set; } = "";
    public string RoomNumber { get; set; } = "";
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; } = BookingStatus.Reserved;

    public bool IsCancelled => Status == BookingStatus.Cancelled;

    public bool CanCheckIn => Status == BookingStatus.Reserved
                              && CheckIn.Date <= DateTime.Today && CheckOut.Date > DateTime.Today;

    // guests who arrived before their check-in
    public bool CanCheckOut => Status == BookingStatus.CheckedIn || (Status == BookingStatus.Reserved && CheckIn.Date < DateTime.Today && CheckOut.Date == DateTime.Today);

    public bool OccupiesRoomToday => Status == BookingStatus.CheckedIn || (Status == BookingStatus.Reserved && CheckIn.Date < DateTime.Today && CheckOut.Date >= DateTime.Today);
}

public static class BookingStatus
{
    public const string Reserved = "Reserved";
    public const string CheckedIn = "Checked in";
    public const string CheckedOut = "Checked out";
    public const string Cancelled = "Cancelled";
}
