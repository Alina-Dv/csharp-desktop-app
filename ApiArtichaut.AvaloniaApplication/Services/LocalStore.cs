using Newtonsoft.Json;

namespace ApiArtichaut.AvaloniaApplication.Services;

public class LocalRecord
{
    public string? Status { get; set; }
    public string? ClientName { get; set; }
}

/// <summary>
///  check-in/check-out and client names on this computer, because the API calls
/// used by the console app have no way to save them
/// </summary>
public class LocalStore
{
    private readonly string _path;
    private readonly Dictionary<string, LocalRecord> _records = new();

    public LocalStore(string? path = null)
    {
        _path = path ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Artichaut", "stays.json");
        try
        {
            if (File.Exists(_path))
                _records = JsonConvert.DeserializeObject<Dictionary<string, LocalRecord>>(File.ReadAllText(_path))
                           ?? new();
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            // Unreadable file keeps a copy before it gets replaced
            try { File.Copy(_path, _path + ".bak", true); } catch (IOException) { }
        }
    }

    // The creation date avoids mixing up bookings if the database is reset and ids restart
    private static string Key(int id, DateTime createdAt) => $"{id}|{createdAt:yyyyMMddHHmmss}";

    public LocalRecord? Find(int id, DateTime createdAt) => _records.GetValueOrDefault(Key(id, createdAt));

    public void Save(int id, DateTime createdAt, string? status = null, string? clientName = null)
    {
        string key = Key(id, createdAt);
        LocalRecord record = _records.GetValueOrDefault(key) ?? new LocalRecord();
        record.Status = status ?? record.Status;
        record.ClientName = clientName ?? record.ClientName;
        _records[key] = record;

        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        File.WriteAllText(_path, JsonConvert.SerializeObject(_records, Formatting.Indented));
    }
}
