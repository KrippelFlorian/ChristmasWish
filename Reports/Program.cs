using System;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using Persistence;

const string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=ChristmasWish;Integrated Security=True";

var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
optionsBuilder.UseSqlServer(connectionString);

await using var context = new ApplicationDbContext(optionsBuilder.Options);

var uow = new UnitOfWork(context);

Console.WriteLine("=== Wunschliste aller Kinder ===");
Console.WriteLine();

var children = await uow.Children.GetAllWithWishesAsync();

if (children.Count == 0)
{
    Console.WriteLine("Keine Kinder in der Datenbank gefunden.");
    return;
}

foreach (var child in children)
{
    Console.WriteLine($"Kind: {child.FirstName} {child.LastName} (Alter: {child.Age}, Geschlecht: {child.Gender})");
    Console.WriteLine($"      Adresse: {child.Address}");

    var allWishes = child.Letters
        .SelectMany(l => l.Wishes.Select(w => new { l.Date, l.Location, w.WishText, w.Priority }))
        .ToList();

    if (allWishes.Count == 0)
    {
        Console.WriteLine("      Keine Wuensche vorhanden.");
    }
    else
    {
        foreach (var wish in allWishes)
        {
            Console.WriteLine($"      - {wish.WishText} (Prioritaet: {wish.Priority}) " +
                              $"[Brief vom {wish.Date:dd.MM.yyyy}, Ablageort: {wish.Location}]");
        }
    }

    Console.WriteLine();
}

Console.WriteLine($"Gesamt: {children.Count} Kind(er), " +
                  $"{children.Sum(c => c.Letters.SelectMany(l => l.Wishes).Count())} Wunsch/Wuensche");
