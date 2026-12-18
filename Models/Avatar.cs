namespace IkawBahala.Models;

// PROFILE BUBBLE
// yung bilog na may initials ng tao (lobby tsaka waiting screen)
// dapat pareho 'to ng avatar() sa wwwroot/js/room.js para pareho yung kulay
public static class Avatar
{
    // "Ana Marie" -> "AM", "ben" -> "B"
    public static string Initials(string? name)
    {
        var parts = (name ?? "?").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return "?";
        var first = char.ToUpperInvariant(parts[0][0]).ToString();
        return parts.Length > 1 ? first + char.ToUpperInvariant(parts[^1][0]) : first;
    }

    // 0 hanggang 5, para sa class na avatar-c0 ... avatar-c5
    public static int ColorIndex(string? name) => (name ?? "").Sum(c => (int)c) % 6;
}

// isang tao sa room, para sa waiting screen ng swipe page
public record RoomPerson(int Id, string Name, bool IsHost, bool Finished);
