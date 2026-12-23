namespace UnitTests;

using System.Threading.Tasks;

using FluentAssertions;

using Persistence;

using Xunit;

[Collection(nameof(MyRepositoryTests))]
public sealed class LetterRepositoryTests : RepositoryTest
{
    public LetterRepositoryTests(RepositoryTestFixture testFixture) : base(testFixture)
    {
    }

    [Fact]
    public async Task GetAll_ShouldReturn6Letters()
    {
        await using var context = TestFixture.CreateDbContext();
        var uow = new UnitOfWork(context);

        var letters = await uow.Letters.GetAsync();

        letters.Should().HaveCount(6);
    }

    [Fact]
    public async Task GetLettersForChild_ShouldReturnCorrectCount()
    {
        await using var context = TestFixture.CreateDbContext();
        var uow = new UnitOfWork(context);

        var maxi = await uow.Children.GetByNameAsync("Maxi", "Musterkind");
        maxi.Should().NotBeNull();

        var letters = await uow.Letters.GetAsync(l => l.ChildId == maxi!.Id);

        letters.Should().HaveCount(2);
    }
}
