namespace WpfApp;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

using Core.Entities;

using Microsoft.EntityFrameworkCore;

using Persistence;

public partial class MainWindow : Window
{
    private const string ConnectionString =
        @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=ChristmasWish;Integrated Security=True";

    private Child?  _selectedChild;
    private Letter? _selectedLetter;
    private Wish?   _selectedWish;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) =>
        {
            await EnsureDatabaseAsync();
            await LoadChildrenAsync();
        };
    }

    private ApplicationDbContext CreateContext()
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseSqlServer(ConnectionString);
        return new ApplicationDbContext(optionsBuilder.Options);
    }

    private async System.Threading.Tasks.Task EnsureDatabaseAsync()
    {
        await using var context = CreateContext();
        await context.Database.MigrateAsync();
    }

    #region Children Tab

    private async System.Threading.Tasks.Task LoadChildrenAsync()
    {
        await using var context = CreateContext();
        var uow      = new UnitOfWork(context);
        var children = await uow.Children.GetAsync(orderBy: q => q.OrderBy(c => c.LastName).ThenBy(c => c.FirstName));

        DgChildren.ItemsSource = children;

        var allChildren = children.ToList();
        CbLetterChild.ItemsSource    = allChildren;
        CbNewLetterChild.ItemsSource = allChildren;
        CbWishChild.ItemsSource      = allChildren;
    }

    private void DgChildren_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selectedChild = DgChildren.SelectedItem as Child;
        if (_selectedChild == null) return;

        TbFirstName.Text     = _selectedChild.FirstName;
        TbLastName.Text      = _selectedChild.LastName;
        TbAge.Text           = _selectedChild.Age.ToString();
        TbAddress.Text       = _selectedChild.Address;
        CbGender.Text        = _selectedChild.Gender;
    }

    private void BtnNewChild_Click(object sender, RoutedEventArgs e)
    {
        _selectedChild       = null;
        DgChildren.SelectedItem = null;
        TbFirstName.Text     = "";
        TbLastName.Text      = "";
        TbAge.Text           = "";
        TbAddress.Text       = "";
        CbGender.SelectedIndex = -1;
    }

    private async void BtnSaveChild_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TbFirstName.Text) || string.IsNullOrWhiteSpace(TbLastName.Text))
        {
            MessageBox.Show("Bitte Vor- und Nachname eingeben.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!int.TryParse(TbAge.Text, out var age))
        {
            MessageBox.Show("Bitte ein gueltiges Alter eingeben.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            await using var context = CreateContext();
            var uow = new UnitOfWork(context);

            if (_selectedChild == null)
            {
                var child = new Child
                {
                    FirstName = TbFirstName.Text.Trim(),
                    LastName  = TbLastName.Text.Trim(),
                    Age       = age,
                    Gender    = (CbGender.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "M",
                    Address   = TbAddress.Text.Trim()
                };
                await uow.Children.AddAsync(child);
            }
            else
            {
                var child = await uow.Children.GetByIdAsync(_selectedChild.Id);
                if (child != null)
                {
                    child.FirstName = TbFirstName.Text.Trim();
                    child.LastName  = TbLastName.Text.Trim();
                    child.Age       = age;
                    child.Gender    = (CbGender.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "M";
                    child.Address   = TbAddress.Text.Trim();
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

    private async void BtnDeleteChild_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedChild == null) return;

        var result = MessageBox.Show(
            $"Kind '{_selectedChild.FirstName} {_selectedChild.LastName}' wirklich loeschen?",
            "Bestaetigung", MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes) return;

        try
        {
            await using var context = CreateContext();
            var uow   = new UnitOfWork(context);
            var child = await uow.Children.GetByIdAsync(_selectedChild.Id);
            if (child != null)
            {
                uow.Children.Remove(child);
                await uow.SaveChangesAsync();
            }

            _selectedChild = null;
            BtnNewChild_Click(sender, e);
            await LoadChildrenAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Fehler beim Loeschen: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    #endregion

    #region Letters Tab

    private async void CbLetterChild_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var child = CbLetterChild.SelectedItem as Child;
        if (child == null) return;

        await LoadLettersAsync(child.Id);
    }

    private async void BtnShowAllLetters_Click(object sender, RoutedEventArgs e)
    {
        CbLetterChild.SelectedItem = null;
        await LoadLettersAsync();
    }

    private async System.Threading.Tasks.Task LoadLettersAsync(int? childId = null)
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

        DgLetters.ItemsSource = letters;

        await using var context2 = CreateContext();
        var allLetters = await context2.Letters
            .Include(l => l.Child)
            .OrderBy(l => l.Child.LastName)
            .ThenBy(l => l.Date)
            .ToListAsync();
        CbWishLetter.ItemsSource = allLetters;
    }

    private void DgLetters_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selectedLetter = DgLetters.SelectedItem as Letter;
        if (_selectedLetter == null) return;

        CbNewLetterChild.SelectedItem = (CbNewLetterChild.ItemsSource as IList<Child>)?
            .FirstOrDefault(c => c.Id == _selectedLetter.ChildId);
        DpLetterDate.SelectedDate    = _selectedLetter.Date;
        TbLetterLocation.Text        = _selectedLetter.Location;
    }

    private void BtnNewLetter_Click(object sender, RoutedEventArgs e)
    {
        _selectedLetter              = null;
        DgLetters.SelectedItem       = null;
        CbNewLetterChild.SelectedIndex = -1;
        DpLetterDate.SelectedDate    = DateTime.Today;
        TbLetterLocation.Text        = "";
    }

    private async void BtnSaveLetter_Click(object sender, RoutedEventArgs e)
    {
        var child = CbNewLetterChild.SelectedItem as Child;
        if (child == null)
        {
            MessageBox.Show("Bitte ein Kind auswaehlen.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!DpLetterDate.SelectedDate.HasValue)
        {
            MessageBox.Show("Bitte ein Datum auswaehlen.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            await using var context = CreateContext();
            var uow = new UnitOfWork(context);

            if (_selectedLetter == null)
            {
                var letter = new Letter
                {
                    ChildId  = child.Id,
                    Date     = DpLetterDate.SelectedDate.Value,
                    Location = TbLetterLocation.Text.Trim()
                };
                await uow.Letters.AddAsync(letter);
            }
            else
            {
                var letter = await uow.Letters.GetByIdAsync(_selectedLetter.Id);
                if (letter != null)
                {
                    letter.ChildId  = child.Id;
                    letter.Date     = DpLetterDate.SelectedDate.Value;
                    letter.Location = TbLetterLocation.Text.Trim();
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

    private async void BtnDeleteLetter_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedLetter == null) return;

        var result = MessageBox.Show("Brief wirklich loeschen?", "Bestaetigung",
            MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes) return;

        try
        {
            await using var context = CreateContext();
            var uow    = new UnitOfWork(context);
            var letter = await uow.Letters.GetByIdAsync(_selectedLetter.Id);
            if (letter != null)
            {
                uow.Letters.Remove(letter);
                await uow.SaveChangesAsync();
            }

            _selectedLetter = null;
            await LoadLettersAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Fehler beim Loeschen: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    #endregion

    #region Wishes Tab

    private async void CbWishChild_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var child = CbWishChild.SelectedItem as Child;
        if (child == null) return;

        await LoadWishesAsync(child.Id);
    }

    private async void BtnShowAllWishes_Click(object sender, RoutedEventArgs e)
    {
        CbWishChild.SelectedItem = null;
        await LoadWishesAsync();
    }

    private async System.Threading.Tasks.Task LoadWishesAsync(int? childId = null)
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

        DgWishes.ItemsSource = wishes;
    }

    private void DgWishes_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selectedWish = DgWishes.SelectedItem as Wish;
        if (_selectedWish == null) return;

        CbWishLetter.SelectedItem = (CbWishLetter.ItemsSource as IList<Letter>)?
            .FirstOrDefault(l => l.Id == _selectedWish.LetterId);
        TbWishText.Text     = _selectedWish.WishText;
        TbWishPriority.Text = _selectedWish.Priority;
    }

    private void BtnNewWish_Click(object sender, RoutedEventArgs e)
    {
        _selectedWish             = null;
        DgWishes.SelectedItem     = null;
        CbWishLetter.SelectedIndex = -1;
        TbWishText.Text           = "";
        TbWishPriority.Text       = "";
    }

    private async void BtnSaveWish_Click(object sender, RoutedEventArgs e)
    {
        var letter = CbWishLetter.SelectedItem as Letter;
        if (letter == null)
        {
            MessageBox.Show("Bitte einen Brief auswaehlen.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(TbWishText.Text))
        {
            MessageBox.Show("Bitte einen Wunsch eingeben.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            await using var context = CreateContext();
            var uow = new UnitOfWork(context);

            if (_selectedWish == null)
            {
                var wish = new Wish
                {
                    LetterId = letter.Id,
                    WishText = TbWishText.Text.Trim(),
                    Priority = TbWishPriority.Text.Trim()
                };
                await uow.Wishes.AddAsync(wish);
            }
            else
            {
                var wish = await uow.Wishes.GetByIdAsync(_selectedWish.Id);
                if (wish != null)
                {
                    wish.LetterId = letter.Id;
                    wish.WishText = TbWishText.Text.Trim();
                    wish.Priority = TbWishPriority.Text.Trim();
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

    private async void BtnDeleteWish_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedWish == null) return;

        var result = MessageBox.Show($"Wunsch '{_selectedWish.WishText}' wirklich loeschen?",
            "Bestaetigung", MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes) return;

        try
        {
            await using var context = CreateContext();
            var uow  = new UnitOfWork(context);
            var wish = await uow.Wishes.GetByIdAsync(_selectedWish.Id);
            if (wish != null)
            {
                uow.Wishes.Remove(wish);
                await uow.SaveChangesAsync();
            }

            _selectedWish = null;
            await LoadWishesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Fehler beim Loeschen: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    #endregion

    #region Overview Tab

    private async void BtnRefreshOverview_Click(object sender, RoutedEventArgs e)
    {
        await LoadOverviewAsync();
    }

    private async System.Threading.Tasks.Task LoadOverviewAsync()
    {
        await using var context = CreateContext();
        var uow      = new UnitOfWork(context);
        var children = await uow.Children.GetAllWithWishesAsync();

        TvOverview.Items.Clear();

        foreach (var child in children)
        {
            var childNode = new TreeViewItem
            {
                Header = $"{child.FirstName} {child.LastName} (Alter: {child.Age}, {child.Gender}) - {child.Address}"
            };

            foreach (var letter in child.Letters.OrderBy(l => l.Date))
            {
                var letterNode = new TreeViewItem
                {
                    Header = $"Brief vom {letter.Date:dd.MM.yyyy} - Ablageort: {letter.Location}"
                };

                foreach (var wish in letter.Wishes)
                {
                    letterNode.Items.Add(new TreeViewItem
                    {
                        Header = $"{wish.WishText} (Prioritaet: {wish.Priority})"
                    });
                }

                childNode.Items.Add(letterNode);
            }

            TvOverview.Items.Add(childNode);
        }
    }

    #endregion
}
