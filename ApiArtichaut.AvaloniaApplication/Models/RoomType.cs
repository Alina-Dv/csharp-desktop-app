namespace ApiArtichaut.AvaloniaApplication.Models;

public record RoomType(int Id, string Name)
{
    public override string ToString() => Name;
}
