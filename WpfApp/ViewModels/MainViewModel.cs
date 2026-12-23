namespace WpfApp.ViewModels;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

using Core.Entities;

using Microsoft.EntityFrameworkCore;

using Persistence;

public class MainViewModel : ViewModelBase
{
    private const string ConnectionString =
        @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=ChristmasWish;Integrated Security=True";

    public MainViewModel()
    {
        NewChildCommand    = new RelayCommand(NewChild);
        SaveChildCommand   = new AsyncRelayCommand(SaveChildAsync);
        DeleteChildCommand = new AsyncRelayCommand(DeleteChildAsync, () => SelectedChild != null);

        NewLetterCommand    = new RelayCommand(NewLetter);
        SaveLetterCommand   = new AsyncRelayCommand(SaveLetterAsync);
        DeleteLetterCommand = new AsyncRelayCommand(DeleteLetterAsync, () => SelectedLetter != null);
        ShowAllLettersCommand = new AsyncRelayCommand(ShowAllLettersAsync);

        NewWishCommand    = new RelayCommand(NewWish);
        SaveWishCommand   = new AsyncRelayCommand(SaveWishAsync);
        DeleteWishCommand = new AsyncRelayCommand(DeleteWishAsync, () => SelectedWish != null);
        ShowAllWishesCommand = new AsyncRelayCommand(ShowAllWishesAsync);

        RefreshOverviewCommand = new AsyncRelayCommand(LoadOverviewAsync);
    }

    public async Task InitializeAsync()
    {
        await EnsureDatabaseAsync();
        await LoadChildrenAsync();
    }

    private ApplicationDbContext CreateContext()
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseSqlServer(ConnectionString);
        return new ApplicationDbContext(optionsBuilder.Options);
    }

    private async Task EnsureDatabaseAsync()
    {
        await using var context = CreateContext();
        await context.Database.MigrateAsync();
    }

    #region Children

    public ObservableCollection<Child> Children { get; } = new();

    private Child? _selectedChild;
    public Child? SelectedChild
    {
        get => _selectedChild;
        set
        {
            if (SetProperty(ref _selectedChild, value))
            {
                if (value != null)
                {
                    EditFirstName = value.FirstName;
                    EditLastName  = value.LastName;
                    EditAge       = value.Age.ToString();
                    EditGender    = value.Gender;
                    EditAddress   = value.Address;
                }
            }
        }
    }

    private string _editFirstName = string.Empty;
    public string EditFirstName { get => _editFirstName; set => SetProperty(ref _editFirstName, value); }

    private string _editLastName = string.Empty;
    public string EditLastName { get => _editLastName; set => SetProperty(ref _editLastName, value); }

    private string _editAge = string.Empty;
    public string EditAge { get => _editAge; set => SetProperty(ref _editAge, value); }

    private string _editGender = "M";
    public string EditGender { get => _editGender; set => SetProperty(ref _editGender, value); }

    private string _editAddress = string.Empty;
    public string EditAddress { get => _editAddress; set => SetProperty(ref _editAddress, value); }

    public ICommand NewChildCommand    { get; }
    public ICommand SaveChildCommand   { get; }
    public ICommand DeleteChildCommand { get; }

    public string[] GenderOptions { get; } = { "M", "W" };

    private async Task LoadChildrenAsync()
    {
        await using var context = CreateContext();
        var uow      = new UnitOfWork(context);
        var children = await uow.Children.GetAsync(orderBy: q => q.OrderBy(c => c.LastName).ThenBy(c => c.FirstName));

        Children.Clear();
        foreach (var child in children) Children.Add(child);

        OnPropertyChanged(nameof(Children));
    }

    private void NewChild()
    {
        SelectedChild = null;
        EditFirstName = string.Empty;
        EditLastName  = string.Empty;
        EditAge       = string.Empty;
        EditGender    = "M";
        EditAddress   = string.Empty;
    }

    private async Task SaveChildAsync()
    {
        if (string.IsNullOrWhiteSpace(EditFirstName) || string.IsNullOrWhiteSpace(EditLastName))
        {
            MessageBox.Show("Bitte Vor- und Nachname eingeben.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!int.TryParse(EditAge, out var age))
        {
            MessageBox.Show("Bitte ein gueltiges Alter eingeben.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            await using var context = CreateContext();
            var uow = new UnitOfWork(context);

            if (SelectedChild == null)
            {
                await uow.Children.AddAsync(new Child
                {
                    FirstName = EditFirstName.Trim(),
                    LastName  = EditLastName.Trim(),
                    Age       = age,
                    Gender    = EditGender,
                    Address   = EditAddress.Trim()
                });
            }
            else
            {
                var child = await uow.Children.GetByIdAsync(SelectedChild.Id);
                if (child != null)
                {
                    child.FirstName = EditFirstName.Trim();
                    child.LastName  = EditLastName.Trim();
                    child.Age       = age;
                    child.Gender    = EditGender;
                    child.Address   = EditAddress.Trim();
                }
            }

            await uow.SaveChangesAsync();
            await LoadChildrenAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Fehler beim Speichern: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task DeleteChildAsync()
    {
        if (SelectedChild == null) return;

        if (MessageBox.Show(
                $"Kind '{SelectedChild.FirstName} {SelectedChild.LastName}' wirklich loeschen?",
                "Bestaetigung", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        try
        {
            await using var context = CreateContext();
            var uow   = new UnitOfWork(context);
            var child = await uow.Children.GetByIdAsync(SelectedChild.Id);
            if (child != null)
            {
                uow.Children.Remove(child);
                await uow.SaveChangesAsync();
            }

            NewChild();
            await LoadChildrenAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Fehler beim Loeschen: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    #endregion

    #region Letters

    public ObservableCollection<Letter> Letters { get; } = new();

    private Letter? _selectedLetter;
    public Letter? SelectedLetter
    {
        get => _selectedLetter;
        set
        {
            if (SetProperty(ref _selectedLetter, value) && value != null)
            {
                EditLetterChild    = Children.FirstOrDefault(c => c.Id == value.ChildId);
                EditLetterDate     = value.Date;
                EditLetterLocation = value.Location;
            }
        }
    }

    private Child? _filterLetterChild;
    public Child? FilterLetterChild
    {
        get => _filterLetterChild;
        set
        {
            if (SetProperty(ref _filterLetterChild, value) && value != null)
                _ = LoadLettersAsync(value.Id);
        }
    }

    private Child? _editLetterChild;
    public Child? EditLetterChild { get => _editLetterChild; set => SetProperty(ref _editLetterChild, value); }

    private DateTime _editLetterDate = DateTime.Today;
    public DateTime EditLetterDate { get => _editLetterDate; set => SetProperty(ref _editLetterDate, value); }

    private string _editLetterLocation = string.Empty;
    public string EditLetterLocation { get => _editLetterLocation; set => SetProperty(ref _editLetterLocation, value); }

    public ICommand NewLetterCommand      { get; }
    public ICommand SaveLetterCommand     { get; }
    public ICommand DeleteLetterCommand   { get; }
    public ICommand ShowAllLettersCommand { get; }

    private async Task LoadLettersAsync(int? childId = null)
    {
        await using var context = CreateContext();
        var uow = new UnitOfWork(context);

        IList<Letter> letters;
        if (childId.HasValue)
        {
            letters = await uow.Letters.GetAsync(
                filter: l => l.ChildId == childId.Value,
                orderBy: q => q.OrderBy(l => l.Date),
                includeProperties: "Child");
        }
        else
        {
            letters = await uow.Letters.GetAsync(
                orderBy: q => q.OrderBy(l => l.Date),
                includeProperties: "Child");
        }

        Letters.Clear();
        foreach (var l in letters) Letters.Add(l);

        AllLetters.Clear();
        await using var context2 = CreateContext();
        var allLetters = await context2.Letters
            .Include(l => l.Child)
            .OrderBy(l => l.Child.LastName)
            .ThenBy(l => l.Date)
            .ToListAsync();
        foreach (var l in allLetters) AllLetters.Add(l);
    }

    private void NewLetter()
    {
        SelectedLetter     = null;
        EditLetterChild    = null;
        EditLetterDate     = DateTime.Today;
        EditLetterLocation = string.Empty;
    }

    private async Task SaveLetterAsync()
    {
        if (EditLetterChild == null)
        {
            MessageBox.Show("Bitte ein Kind auswaehlen.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            await using var context = CreateContext();
            var uow = new UnitOfWork(context);

            if (SelectedLetter == null)
            {
                await uow.Letters.AddAsync(new Letter
                {
                    ChildId  = EditLetterChild.Id,
                    Date     = EditLetterDate,
                    Location = EditLetterLocation.Trim()
                });
            }
            else
            {
                var letter = await uow.Letters.GetByIdAsync(SelectedLetter.Id);
                if (letter != null)
                {
                    letter.ChildId  = EditLetterChild.Id;
                    letter.Date     = EditLetterDate;
                    letter.Location = EditLetterLocation.Trim();
                }
            }

            await uow.SaveChangesAsync();
            await LoadLettersAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Fehler beim Speichern: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task DeleteLetterAsync()
    {
        if (SelectedLetter == null) return;

        if (MessageBox.Show("Brief wirklich loeschen?", "Bestaetigung",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        try
        {
            await using var context = CreateContext();
            var uow    = new UnitOfWork(context);
            var letter = await uow.Letters.GetByIdAsync(SelectedLetter.Id);
            if (letter != null)
            {
                uow.Letters.Remove(letter);
                await uow.SaveChangesAsync();
            }

            SelectedLetter = null;
            await LoadLettersAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Fehler beim Loeschen: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task ShowAllLettersAsync()
    {
        FilterLetterChild = null;
        OnPropertyChanged(nameof(FilterLetterChild));
        await LoadLettersAsync();
    }

    #endregion

    #region Wishes

    public ObservableCollection<Wish>   Wishes     { get; } = new();
    public ObservableCollection<Letter> AllLetters { get; } = new();

    private Wish? _selectedWish;
    public Wish? SelectedWish
    {
        get => _selectedWish;
        set
        {
            if (SetProperty(ref _selectedWish, value) && value != null)
            {
                EditWishLetter   = AllLetters.FirstOrDefault(l => l.Id == value.LetterId);
                EditWishText     = value.WishText;
                EditWishPriority = value.Priority;
            }
        }
    }

    private Child? _filterWishChild;
    public Child? FilterWishChild
    {
        get => _filterWishChild;
        set
        {
            if (SetProperty(ref _filterWishChild, value) && value != null)
                _ = LoadWishesAsync(value.Id);
        }
    }

    private Letter? _editWishLetter;
    public Letter? EditWishLetter { get => _editWishLetter; set => SetProperty(ref _editWishLetter, value); }

    private string _editWishText = string.Empty;
    public string EditWishText { get => _editWishText; set => SetProperty(ref _editWishText, value); }

    private string _editWishPriority = string.Empty;
    public string EditWishPriority { get => _editWishPriority; set => SetProperty(ref _editWishPriority, value); }

    public ICommand NewWishCommand      { get; }
    public ICommand SaveWishCommand     { get; }
    public ICommand DeleteWishCommand   { get; }
    public ICommand ShowAllWishesCommand { get; }

    private async Task LoadWishesAsync(int? childId = null)
    {
        await using var context = CreateContext();
        var uow = new UnitOfWork(context);

        IList<Wish> wishes;
        if (childId.HasValue)
        {
            wishes = await uow.Wishes.GetWishesByChildIdAsync(childId.Value);
        }
        else
        {
            wishes = await uow.Wishes.GetAsync(
                orderBy: q => q.OrderBy(w => w.WishText),
                includeProperties: new[] { "Letter", "Letter.Child" });
        }

        Wishes.Clear();
        foreach (var w in wishes) Wishes.Add(w);
    }

    private void NewWish()
    {
        SelectedWish     = null;
        EditWishLetter   = null;
        EditWishText     = string.Empty;
        EditWishPriority = string.Empty;
    }

    private async Task SaveWishAsync()
    {
        if (EditWishLetter == null)
        {
            MessageBox.Show("Bitte einen Brief auswaehlen.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(EditWishText))
        {
            MessageBox.Show("Bitte einen Wunsch eingeben.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            await using var context = CreateContext();
            var uow = new UnitOfWork(context);

            if (SelectedWish == null)
            {
                await uow.Wishes.AddAsync(new Wish
                {
                    LetterId = EditWishLetter.Id,
                    WishText = EditWishText.Trim(),
                    Priority = EditWishPriority.Trim()
                });
            }
            else
            {
                var wish = await uow.Wishes.GetByIdAsync(SelectedWish.Id);
                if (wish != null)
                {
                    wish.LetterId = EditWishLetter.Id;
                    wish.WishText = EditWishText.Trim();
                    wish.Priority = EditWishPriority.Trim();
                }
            }

            await uow.SaveChangesAsync();
            await LoadWishesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Fehler beim Speichern: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task DeleteWishAsync()
    {
        if (SelectedWish == null) return;

        if (MessageBox.Show($"Wunsch '{SelectedWish.WishText}' wirklich loeschen?",
                "Bestaetigung", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        try
        {
            await using var context = CreateContext();
            var uow  = new UnitOfWork(context);
            var wish = await uow.Wishes.GetByIdAsync(SelectedWish.Id);
            if (wish != null)
            {
                uow.Wishes.Remove(wish);
                await uow.SaveChangesAsync();
            }

            SelectedWish = null;
            await LoadWishesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Fehler beim Loeschen: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task ShowAllWishesAsync()
    {
        FilterWishChild = null;
        OnPropertyChanged(nameof(FilterWishChild));
        await LoadWishesAsync();
    }

    #endregion

    #region Overview

    public ObservableCollection<OverviewChildItem> OverviewItems { get; } = new();

    public ICommand RefreshOverviewCommand { get; }

    private async Task LoadOverviewAsync()
    {
        await using var context = CreateContext();
        var uow      = new UnitOfWork(context);
        var children = await uow.Children.GetAllWithWishesAsync();

        OverviewItems.Clear();

        foreach (var child in children)
        {
            var childItem = new OverviewChildItem
            {
                Header = $"{child.FirstName} {child.LastName} (Alter: {child.Age}, {child.Gender}) - {child.Address}"
            };

            foreach (var letter in child.Letters.OrderBy(l => l.Date))
            {
                var letterItem = new OverviewLetterItem
                {
                    Header = $"Brief vom {letter.Date:dd.MM.yyyy} - Ablageort: {letter.Location}"
                };

                foreach (var wish in letter.Wishes)
                {
                    letterItem.Wishes.Add(new OverviewWishItem
                    {
                        Header = $"{wish.WishText} (Prioritaet: {wish.Priority})"
                    });
                }

                childItem.Letters.Add(letterItem);
            }

            OverviewItems.Add(childItem);
        }
    }

    #endregion
}

public class OverviewChildItem
{
    public string Header { get; set; } = string.Empty;
    public ObservableCollection<OverviewLetterItem> Letters { get; } = new();
}

public class OverviewLetterItem
{
    public string Header { get; set; } = string.Empty;
    public ObservableCollection<OverviewWishItem> Wishes { get; } = new();
}

public class OverviewWishItem
{
    public string Header { get; set; } = string.Empty;
}
