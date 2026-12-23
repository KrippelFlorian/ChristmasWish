namespace Persistence;

using Base.Persistence;

using Core.Contracts;

public class UnitOfWork : BaseUnitOfWork, IUnitOfWork
{
    public UnitOfWork(ApplicationDbContext context) : base(context)
    {
        Children = new ChildRepository(context);
        Letters  = new LetterRepository(context);
        Wishes   = new WishRepository(context);
    }

    public IChildRepository  Children { get; }
    public ILetterRepository Letters  { get; }
    public IWishRepository   Wishes   { get; }
}
