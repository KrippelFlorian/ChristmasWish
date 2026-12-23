namespace Persistence;

using Base.Persistence;

using Core.Contracts;
using Core.Entities;

public class LetterRepository : GenericRepository<Letter>, ILetterRepository
{
    public LetterRepository(ApplicationDbContext context) : base(context)
    {
    }
}
