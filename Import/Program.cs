using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using Core.Entities;

using Microsoft.EntityFrameworkCore;

using Persistence;

const string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=ChristmasWish;Integrated Security=True";

Console.WriteLine("=== ChristmasWish Importer ===");
Console.WriteLine();

if (args.Length == 0)
{
    Console.WriteLine("Bitte geben Sie das Verzeichnis mit den Briefen als Argument an.");
    Console.WriteLine("Verwendung: Import <Verzeichnis>");
    return;
}

var directory = args[0];

if (!Directory.Exists(directory))
{
    Console.WriteLine($"Verzeichnis '{directory}' nicht gefunden.");
    return;
}

var txtFiles = Directory.GetFiles(directory, "*.txt");
if (txtFiles.Length == 0)
{
    Console.WriteLine("Keine .txt Dateien im Verzeichnis gefunden.");
    return;
}

var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
optionsBuilder.UseSqlServer(connectionString);

await using var context = new ApplicationDbContext(optionsBuilder.Options);
await context.Database.MigrateAsync();

Console.WriteLine($"{txtFiles.Length} Datei(en) gefunden.");
Console.WriteLine();

foreach (var filePath in txtFiles)
{
    var fileName = Path.GetFileNameWithoutExtension(filePath);
    Console.Write($"Verarbeite: {Path.GetFileName(filePath)} ... ");

    if (!fileName.Contains('#'))
    {
        Console.WriteLine("UEBERSPRUNGEN (ungueltiger Dateiname)");
        continue;
    }

    try
    {
        var namePart = fileName.Split('#')[0];

        var (firstName, lastName) = SplitName(namePart);

        var lines = await File.ReadAllLinesAsync(filePath);
        if (lines.Length < 3)
        {
            Console.WriteLine("UEBERSPRUNGEN (zu wenig Zeilen)");
            continue;
        }

        var childParts = lines[0].Split(';');
        if (childParts.Length < 3)
        {
            Console.WriteLine("UEBERSPRUNGEN (ungueltige Kind-Daten)");
            continue;
        }

        var age     = int.Parse(childParts[0]);
        var gender  = childParts[1].Trim();
        var address = childParts[2].Trim();

        var letterParts = lines[1].Split(';');
        if (letterParts.Length < 2)
        {
            Console.WriteLine("UEBERSPRUNGEN (ungueltige Brief-Daten)");
            continue;
        }

        var date     = DateTime.ParseExact(letterParts[0].Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture);
        var location = letterParts[1].Trim();

        var wishes = new List<(string WishText, string Priority)>();
        for (var i = 2; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;

            var wishParts = lines[i].Split(';');
            if (wishParts.Length < 2) continue;

            wishes.Add((wishParts[0].Trim(), wishParts[1].Trim()));
        }

        var child = await context.Children
            .FirstOrDefaultAsync(c => c.FirstName == firstName && c.LastName == lastName);

        if (child == null)
        {
            child = new Child
            {
                FirstName = firstName,
                LastName  = lastName,
                Age       = age,
                Gender    = gender,
                Address   = address
            };
            await context.Children.AddAsync(child);
            await context.SaveChangesAsync();
        }

        var existingWishes = await context.Wishes
            .Include(w => w.Letter)
            .Where(w => w.Letter.ChildId == child.Id)
            .Select(w => w.WishText)
            .ToListAsync();

        var newWishes = wishes
            .Where(w => !existingWishes.Contains(w.WishText))
            .ToList();

        if (newWishes.Count == 0)
        {
            Console.WriteLine("UEBERSPRUNGEN (alle Wuensche bereits vorhanden)");
            continue;
        }

        var letter = new Letter
        {
            ChildId  = child.Id,
            Date     = date,
            Location = location
        };
        await context.Letters.AddAsync(letter);
        await context.SaveChangesAsync();

        foreach (var (wishText, priority) in newWishes)
        {
            var wish = new Wish
            {
                LetterId = letter.Id,
                WishText = wishText,
                Priority = priority
            };
            await context.Wishes.AddAsync(wish);
        }

        await context.SaveChangesAsync();

        var bakPath = Path.ChangeExtension(filePath, ".bak");
        File.Move(filePath, bakPath, overwrite: true);

        Console.WriteLine($"OK ({newWishes.Count} Wunsch/Wuensche importiert)");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"FEHLER: {ex.Message}");
    }
}

Console.WriteLine();
Console.WriteLine("Import abgeschlossen.");

static (string FirstName, string LastName) SplitName(string name)
{
    for (var i = 1; i < name.Length; i++)
    {
        if (char.IsUpper(name[i]))
        {
            return (name[..i], name[i..]);
        }
    }

    return (name, string.Empty);
}
