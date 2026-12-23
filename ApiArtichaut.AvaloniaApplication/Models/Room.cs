namespace ApiArtichaut.AvaloniaApplication.Models;

public class Room
{
    public string Number { get; set; } = "";
    public string Type { get; set; } = "";
    public int Capacity { get; set; }
    public decimal Price { get; set; }
    public bool IsOccupied { get; set; }
    public bool IsOutOfService { get; set; }

    public bool IsFree => !IsOccupied && !IsOutOfService;
    
    public string StatusText
    {
        get
        {
            if (IsOccupied)
                return "Occupied";
            else if (IsOutOfService)
                return "Out of service";
            else
                return "Free";
        }
    }
    
    public override string ToString() => $"{Number} - {Type} ({Capacity} pers.)";
}
