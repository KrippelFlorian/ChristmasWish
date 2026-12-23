namespace Persistence;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Base.Persistence;

using Core.Contracts;
using Core.Entities;

using Microsoft.EntityFrameworkCore;

public class WishRepository : GenericRepository<Wish>, IWishRepository
{
    public WishRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IList<Wish>> GetWishesByChildIdAsync(int childId)
    {
        return await DbSet
            .Include(w => w.Letter)
            .ThenInclude(l => l.Child)
            .Where(w => w.Letter.ChildId == childId)
            .OrderBy(w => w.Letter.Date)
            .ThenBy(w => w.Priority)
            .ToListAsync();
    }
}
