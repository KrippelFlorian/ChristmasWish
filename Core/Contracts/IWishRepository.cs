namespace Core.Contracts;

using System.Collections.Generic;
using System.Threading.Tasks;

using Base.Core.Contracts;

using Core.Entities;

public interface IWishRepository : IGenericRepository<Wish>
{
    Task<IList<Wish>> GetWishesByChildIdAsync(int childId);
}
