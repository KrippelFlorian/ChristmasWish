namespace UnitTests;

using System.Linq;
using System.Threading.Tasks;

using FluentAssertions;

using Persistence;

using Xunit;

[Collection(nameof(MyRepositoryTests))]
public sealed class WishRepositoryTests : RepositoryTest
{
    public WishRepositoryTests(RepositoryTestFixture testFixture) : base(testFixture)
    {
    }

    [Fact]
    public async Task GetAll_ShouldReturn8Wishes()
    {
        await using var context = TestFixture.CreateDbContext();
        var uow = new UnitOfWork(context);

        var wishes = await uow.Wishes.GetAsync();

        wishes.Should().HaveCount(8);
    }

    [Fact]
    public async Task GetWishesByChildId_ShouldReturnCorrectWishes()
    {
        await using var context = TestFixture.CreateDbContext();
        var uow = new UnitOfWork(context);

        var maxi = await uow.Children.GetByNameAsync("Maxi", "Musterkind");
        maxi.Should().NotBeNull();

        var wishes = await uow.Wishes.GetWishesByChildIdAsync(maxi!.Id);

        wishes.Should().HaveCount(3);
        wishes.Select(w => w.WishText).Should().Contain("Auto");
        wishes.Select(w => w.WishText).Should().Contain("Rad");
        wishes.Select(w => w.WishText).Should().Contain("Hubschrauber");
    }

    [Fact]
    public async Task GetWishesByChildId_ShouldReturnEmptyForChildWithNoWishes()
    {
        await using var context = TestFixture.CreateDbContext();
        var uow = new UnitOfWork(context);

        var wishes = await uow.Wishes.GetWishesByChildIdAsync(9999);

        wishes.Should().BeEmpty();
    }
}
