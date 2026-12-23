namespace Core.Contracts;

using System.Collections.Generic;
using System.Threading.Tasks;

using Base.Core.Contracts;

using Core.Entities;

public interface IChildRepository : IGenericRepository<Child>
{
    Task<Child?> GetByNameAsync(string firstName, string lastName);
    Task<IList<Child>> GetAllWithWishesAsync();
}
