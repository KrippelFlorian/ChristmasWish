namespace Core.Contracts;

using Base.Core.Contracts;

public interface IUnitOfWork : IBaseUnitOfWork
{
    IChildRepository  Children { get; }
    ILetterRepository Letters  { get; }
    IWishRepository   Wishes   { get; }
}
