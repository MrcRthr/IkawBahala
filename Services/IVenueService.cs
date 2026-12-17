using IkawBahala.Models;

namespace IkawBahala.Services;

// VENUE SERVICE CONTRACT
// lahat ng CRUD (create, read, update, delete) ng places, gamit ng admin pages
public interface IVenueService
{
    // READ: lahat, pwedeng may search (pangalan o address) tsaka category
    Task<List<Venue>> GetAllAsync(string? search = null, Category? category = null);

    // READ: isa, null kung wala
    Task<Venue?> GetAsync(int id);

    // may iba nang place na ganito yung pangalan + category? (iwas doble)
    Task<bool> ExistsAsync(string name, Category category, int? exceptId = null);

    // CREATE
    Task CreateAsync(Venue venue);

    // UPDATE: false kung wala na yung place
    Task<bool> UpdateAsync(Venue venue);

    // ilang room ang gumamit ng place na 'to (para sa delete warning)
    Task<int> CountRoomsUsingAsync(int id);

    // DELETE: kasama yung mga room na gumamit nito, false kung wala na yung place
    Task<bool> DeleteAsync(int id);
}
