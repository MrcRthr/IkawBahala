using IkawBahala.Models;

namespace IkawBahala.Services;

// MATCH SERVICE CONTRACT
// sine-save yung votes tapos dine-decide kung match, tie o no match
public interface IMatchService
{
    // ibabalik yung venue id kung dahil sa swipe na 'to nagkasundo lahat, kung hindi null
    Task<int?> RecordSwipeAsync(Room room, string userId, int venueId, bool liked);

    // tapos na sa deck yung tao, pag tapos na lahat dine-decide yung result
    Task FinishAsync(Room room, string userId);

    // mga place id na pinakamaraming like (yung tie)
    Task<List<int>> GetTiedVenueIdsAsync(int roomId, int round);
}
