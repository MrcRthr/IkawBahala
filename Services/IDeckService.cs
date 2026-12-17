using IkawBahala.Models;

namespace IkawBahala.Services;

// DECK SERVICE CONTRACT
// interface para naka-depend yung controllers sa "ano" lang, hindi sa "paano" (SOLID: dependency inversion)
// tsaka para madaling palitan o i-test
public interface IDeckService
{
    // shuffled na deck para sa room (may distance limit)
    Task<List<Venue>> GetDeckAsync(FilterViewModel f, int seed);

    // list para sa solo, pinakamalapit una (walang distance limit)
    Task<List<SoloPlace>> GetNearestAsync(FilterViewModel f);
}
