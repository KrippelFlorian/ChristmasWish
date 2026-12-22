namespace UnitTests;

using System;

using Microsoft.EntityFrameworkCore;

using Persistence;

using System.Threading.Tasks;

using Core.Entities;

using Xunit;

public class RepositoryTestFixture : RepositoryTestFixtureBase<ApplicationDbContext>, IAsyncLifetime
{
    public async Task InitializeAsync()
    {
        //drop and recreate the test Db every time. 

        await InitializeDatabase();
    }

    public async Task DisposeAsync()
    {
        await Task.CompletedTask;
    }

    private async Task InitializeDatabase()
    {
        using (var dbContext = CreateDbContext())
        {
            await dbContext.Database.EnsureDeletedAsync();
            await dbContext.Database.MigrateAsync();

            await ImportDataAsync(dbContext);

            await dbContext.SaveChangesAsync();
        }
    }


    private async Task ImportDataAsync(ApplicationDbContext dbContext)
    {
        var children = new Child[]
        {
            new Child()
            {
                Name    = "Maxi",
                Age     = 5,
                Gender  = "m",
                Address = "Musterstrasse 3"
            },
            new Child()
            {
                Name    = "Anna",
                Age     = 4,
                Gender  = "w",
                Address = "Mustergasse 5"
            },
            new Child()
            {
                Name    = "Eva",
                Age     = 6,
                Gender  = "w",
                Address = "Himmelstrasse 17"
            },
            new Child()
            {
                Name    = "Adam",
                Age     = 6,
                Gender  = "m",
                Address = "Hoelle 9"
            }
        };

        var letter = new Letter[]
        {
            new Letter()
            {
                Child    = children[0],
                Date     = new DateTime(2023, 11, 20),
                Location = "Fensterbank"
            },
            new Letter()
            {
                Child    = children[0],
                Date     = new DateTime(2023, 11, 22),
                Location = "Fensterbank"
            },

            new Letter()
            {
                Child    = children[1],
                Date     = new DateTime(2023, 11, 21),
                Location = "Kamin"
            },

            new Letter()
            {
                Child    = children[2],
                Date     = new DateTime(2023, 12, 21),
                Location = "Haustuere"
            },

            new Letter()
            {
                Child    = children[3],
                Date     = new DateTime(2023, 12, 21),
                Location = "Haustuere"
            },
            new Letter()
            {
                Child    = children[3],
                Date     = new DateTime(2023, 12, 21),
                Location = "Haustuere"
            },
        };

        var wishes = new Wish[]
        {
            new Wish()
            {
                Priority = "wichtig",
                Letter   = letter[0],
                WishText = "Auto"
            },
            new Wish()
            {
                Priority = "optional",
                Letter   = letter[0],
                WishText = "Rad"
            },

            new Wish()
            {
                Priority = "vielleicht",
                Letter   = letter[1],
                WishText = "Hubschrauber"
            },

            new Wish()
            {
                Priority = "Prio 1",
                Letter   = letter[2],
                WishText = "Hubschrauber"
            },

            new Wish()
            {
                Priority = "Prio 2",
                Letter   = letter[3],
                WishText = "Apfel"
            },

            new Wish()
            {
                Priority = "geht so",
                Letter   = letter[4],
                WishText = "Eisenbahn"
            },
            new Wish()
            {
                Priority = "geht so",
                Letter   = letter[4],
                WishText = "Eisenbahn"
            },

            new Wish()
            {
                Priority = "brauche ich unbedingt",
                Letter   = letter[5],
                WishText = "Pupe"
            },
        };
        await dbContext.Set<Wish>().AddRangeAsync(wishes);
    }

    public override ApplicationDbContext CreateDbContext()
    {
        var connectString = @"Data Source = (LocalDB)\MSSQLLocalDB; Initial Catalog = ChristmasWish_Test; Integrated Security = True";

        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

        optionsBuilder.UseSqlServer(connectString, x => x.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.GetName().Name));

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}