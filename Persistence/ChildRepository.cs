namespace Persistence;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Base.Persistence;

using Core.Contracts;
using Core.Entities;

using Microsoft.EntityFrameworkCore;

public class ChildRepository : GenericRepository<Child>, IChildRepository
{
    public ChildRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Child?> GetByNameAsync(string firstName, string lastName)
    {
        return await DbSet
            .FirstOrDefaultAsync(c => c.FirstName == firstName && c.LastName == lastName);
    }

    public async Task<IList<Child>> GetAllWithWishesAsync()
    {
        return await DbSet
            .Include(c => c.Letters)
            .ThenInclude(l => l.Wishes)
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .ToListAsync();
    }
}
