using IkawBahala.Data;
using IkawBahala.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace IkawBahala.Services;

// USER MANAGER
// kapareho ng built-in, pero bago burahin yung account (Manage -> Personal data -> Delete)
// tinatanggal muna yung rooms niya, memberships tsaka votes
// kung hindi, haharangin ng database kasi naka-link pa sila (mag-crash yung delete)
public class AppUserManager : UserManager<AppUser>
{
    private readonly ApplicationDbContext _db;

    public AppUserManager(IUserStore<AppUser> store, IOptions<IdentityOptions> options,
        IPasswordHasher<AppUser> hasher, IEnumerable<IUserValidator<AppUser>> userValidators,
        IEnumerable<IPasswordValidator<AppUser>> passwordValidators, ILookupNormalizer normalizer,
        IdentityErrorDescriber errors, IServiceProvider services, ILogger<UserManager<AppUser>> logger,
        ApplicationDbContext db)
        : base(store, options, hasher, userValidators, passwordValidators, normalizer, errors, services, logger)
        => _db = db;

    public override async Task<IdentityResult> DeleteAsync(AppUser user)
    {
        // rooms na siya yung host: buong room tanggal (members tsaka swipes, cascade)
        var hosted = await _db.Rooms.Where(r => r.HostId == user.Id).ToListAsync();
        _db.Rooms.RemoveRange(hosted);

        // sa rooms ng iba: yung votes tsaka membership lang niya
        _db.Swipes.RemoveRange(await _db.Swipes.Where(s => s.UserId == user.Id).ToListAsync());
        _db.RoomMembers.RemoveRange(await _db.RoomMembers.Where(m => m.UserId == user.Id).ToListAsync());
        await _db.SaveChangesAsync();

        return await base.DeleteAsync(user);
    }
}
