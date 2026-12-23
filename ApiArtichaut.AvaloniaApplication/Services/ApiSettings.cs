using Newtonsoft.Json;

namespace ApiArtichaut.AvaloniaApplication.Services;

/// <summary>Read from appsettings.json, so the hotel can change the server without rebuilding</summary>
public class ApiSettings
{
    public string ApiBaseUrl { get; set; } = "http://localhost:8080/api/";
    public bool UseFakeData { get; set; }
    public bool StaffOnly { get; set; } = true;

    public static ApiSettings Load()
    {
        try
        {
            string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            return JsonConvert.DeserializeObject<ApiSettings>(File.ReadAllText(path)) ?? new ApiSettings();
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            return new ApiSettings();
        }
    }
}
