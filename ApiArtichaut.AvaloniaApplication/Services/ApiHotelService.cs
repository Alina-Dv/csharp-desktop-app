using ApiArtichaut.AvaloniaApplication.Models;
using ApiArtichaut.Client.Dtos;
using ApiArtichaut.Client.Services;
using ApiArtichaut.Dtos;
using Newtonsoft.Json;
using ApiStatus = ApiArtichaut.Dtos.BookingStatus;
using BookingStatus = ApiArtichaut.AvaloniaApplication.Models.BookingStatus;

namespace ApiArtichaut.AvaloniaApplication.Services;

/// <summary>Uses the services of the console app and turns their DTOs into models</summary>
public class ApiHotelService : IHotelService
{
    private readonly HttpClient _http;
    private readonly ApiClient _api;
    private readonly AuthService _auth;
    private readonly BookingsService _bookings;
    private readonly RoomsService _rooms;
    private readonly Session _session = new();
    private readonly LocalStore _store;
    private readonly bool _staffOnly;
    private bool _loggedIn;

    public ApiHotelService(ApiSettings settings, HttpClient? httpClient = null, LocalStore? store = null)
    {
        httpClient ??= new HttpClient
        {
            BaseAddress = new Uri(settings.ApiBaseUrl.TrimEnd('/') + "/"),
            Timeout = TimeSpan.FromSeconds(10)
        };
        _http = httpClient;
        _api = new ApiClient(httpClient);
        _auth = new AuthService(_api, _session);
        _bookings = new BookingsService(_api, _session);
        _rooms = new RoomsService(_api, _bookings);
        _store = store ?? new LocalStore();
        _staffOnly = settings.StaffOnly;
    }

    public async Task LoginAsync(string email, string password)
    {
        Logout(); // never sends an old token with a new login
        var result = await _auth.LoginAsync(email, password);
        if (result.Error is ApiError.Unauthorized or ApiError.Forbidden or ApiError.NotFound)
            throw new HotelException($"Login refused by the server ({(int)result.Error} {result.Error}). {result.Message}");

        LoginResponseDto user = Unwrap(result);
        
        if (_staffOnly && user.GuestId is not null)
        {
            Logout();
            throw new HotelException("This is a guest account. Please use a staff account.");
        }
        _loggedIn = true;
    }

    public void Logout()
    {
        _http.DefaultRequestHeaders.Authorization = null;
        _loggedIn = false;
    }

    public async Task<List<Room>> GetRoomsAsync()
    {
        CheckSession();
        var rooms = Unwrap(await _rooms.GetAllRoomsAsync());
        var types = await GetRoomTypesAsync();
        var bookings = await GetBookingsAsync();
        var occupied = bookings.Where(b => b.OccupiesRoomToday).Select(b => b.RoomId).ToHashSet();

        return rooms.Select(r => new Room
        {
            Number = r.Number.ToString(),
            Type = types.FirstOrDefault(t => t.Id == r.TypeId)?.Name ?? $"Type {r.TypeId}",
            Capacity = r.Capacity,
            Price = r.Price,
            IsOccupied = occupied.Contains(r.Id),
            IsOutOfService = !r.Available
        }).ToList();
    }

    public async Task<List<RoomType>> GetRoomTypesAsync()
    {
        CheckSession();
        var types = Unwrap(await _api.GetAsync<List<RoomTypeDto>>("room-types"));
        return types.Select(t => new RoomType(t.Id, t.Title ?? $"Type {t.Id}")).ToList();
    }

    public async Task<List<Booking>> GetBookingsAsync(DateTime? from = null, DateTime? to = null, string? client = null)
    {
        CheckSession();
        var bookings = Unwrap(await _bookings.GetAllBookingsAsync());
        var rooms = Unwrap(await _rooms.GetAllRoomsAsync()).ToDictionary(r => r.Id, r => r.Number);

        return BookingFilter.Apply(bookings.Select(b => ToModel(b, rooms)), from, to, client);
    }

    public async Task<Booking> CreateBookingAsync(BookingRequestDto request)
    {
        var result = await _bookings.CreateBookingAsync(request);
        BookingsResponseDto created = Unwrap(result);
        string name = $"{request.FirstName} {request.LastName}";
        try { _store.Save(created.Id, created.CreatedAt, clientName: name); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // The booking still exists on the server, if it fails
        }

        var rooms = (await _rooms.GetAllRoomsAsync()).Value?.ToDictionary(r => r.Id, r => r.Number) ?? new();
        Booking booking = ToModel(created, rooms);
        booking.ClientName = name;
        return booking;
    }

    public Task CheckInAsync(Booking booking) => SetStatus(booking, booking.CanCheckIn, BookingStatus.CheckedIn);

    public Task CheckOutAsync(Booking booking) => SetStatus(booking, booking.CanCheckOut, BookingStatus.CheckedOut);

    private Task SetStatus(Booking booking, bool allowed, string status)
    {
        CheckSession();
        if (!allowed) throw new HotelException($"Not possible: this reservation is \"{booking.Status}\".");
        _store.Save(booking.Id, booking.CreatedAt, status: status);
        booking.Status = status;
        return Task.CompletedTask;
    }

    // converts booking from api dto into model used for screens
    private Booking ToModel(BookingsResponseDto dto, Dictionary<int, int> rooms)
    {
        {
            LocalRecord? local = _store.Find(dto.Id, dto.CreatedAt);
            string name = local?.ClientName ?? $"Guest #{dto.GuestId}";

            return new Booking
            {
                Id = dto.Id,
                RoomId = dto.RoomId,
                ClientName = name,
                RoomNumber = rooms.TryGetValue(dto.RoomId, out int number) ? number.ToString() : "?",
                CheckIn = dto.StartDate.ToDateTime(TimeOnly.MinValue),
                CheckOut = dto.EndDate.ToDateTime(TimeOnly.MinValue),
                CreatedAt = dto.CreatedAt,
                Price = dto.Price,

                Status = dto.Status switch
                {
                    ApiStatus.Cancelled => BookingStatus.Cancelled,
                    ApiStatus.Completed => BookingStatus.CheckedOut,
                    _ => local?.Status ?? BookingStatus.Reserved
                }
            };
        }
    }

    private void CheckSession()
    {
        if (!_loggedIn || !_session.IsActive) throw new HotelException("Your session has expired. Please log in again.", true);
    }

    // if success returns data, if failure gives an error
    private static T Unwrap<T>(ApiResult<T> result) where T : class
    {
        if (result.IsSuccess) return result.Value!;

        string details = string.IsNullOrWhiteSpace(result.Message) ? "" : " " + result.Message;
        
        throw result.Error switch
        {
            ApiError.Network => new HotelException("Cannot reach the server."),
            ApiError.Unauthorized => new HotelException("Please log in again.", true),
            _ => new HotelException($"Request failed ({result.Error}). {result.Message}")
        };
    }

    private class GuestDto
    {
        [JsonProperty("id")] public int Id { get; set; }
        [JsonProperty("firstName")] public string? FirstName { get; set; }
        [JsonProperty("lastName")] public string? LastName { get; set; }
    }
}
