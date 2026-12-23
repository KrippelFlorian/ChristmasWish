namespace UnitTests;

using System.Linq;
using System.Threading.Tasks;

using FluentAssertions;

using Persistence;

using Xunit;

[Collection(nameof(MyRepositoryTests))]
public sealed class ChildRepositoryTests : RepositoryTest
{
    public ChildRepositoryTests(RepositoryTestFixture testFixture) : base(testFixture)
    {
    }

    [Fact]
    public async Task GetAll_ShouldReturn4Children()
    {
        await using var context = TestFixture.CreateDbContext();
        var uow = new UnitOfWork(context);

        var children = await uow.Children.GetAsync();

        children.Should().HaveCount(4);
    }

    [Fact]
    public async Task GetByName_ShouldFindExistingChild()
    {
        await using var context = TestFixture.CreateDbContext();
        var uow = new UnitOfWork(context);

        var child = await uow.Children.GetByNameAsync("Maxi", "Musterkind");

        child.Should().NotBeNull();
        child!.Age.Should().Be(5);
    }

    [Fact]
    public async Task GetByName_ShouldReturnNullForNonExistent()
    {
        await using var context = TestFixture.CreateDbContext();
        var uow = new UnitOfWork(context);

        var child = await uow.Children.GetByNameAsync("Nobody", "Exists");

        child.Should().BeNull();
    }

    [Fact]
    public async Task GetAllWithWishes_ShouldIncludeLettersAndWishes()
    {
        await using var context = TestFixture.CreateDbContext();
        var uow = new UnitOfWork(context);

        var children = await uow.Children.GetAllWithWishesAsync();

        children.Should().NotBeEmpty();
        var maxi = children.First(c => c.FirstName == "Maxi");
        maxi.Letters.Should().HaveCount(2);
        maxi.Letters.SelectMany(l => l.Wishes).Should().HaveCount(3);
    }

    [Fact]
    public async Task AddChild_ShouldPersist()
    {
        await using var context = TestFixture.CreateDbContext();
        var uow = new UnitOfWork(context);

        await uow.Children.AddAsync(new Core.Entities.Child
        {
            FirstName = "Neu",
            LastName  = "Kind",
            Age       = 3,
            Gender    = "M",
            Address   = "Teststrasse 1, 4000 Linz"
        });
        await uow.SaveChangesAsync();

        await using var context2 = TestFixture.CreateDbContext();
        var uow2  = new UnitOfWork(context2);
        var found = await uow2.Children.GetByNameAsync("Neu", "Kind");
        found.Should().NotBeNull();

        context2.Children.Remove(found!);
        await context2.SaveChangesAsync();
    }
}