using System;
using System.IO;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class AddItemScreen : UserControl
{
    private readonly string _filePath;
    private readonly Action _onBack;

    public AddItemScreen()
        : this(MainWindow.DataFilePath, static () => { })
    {
    }

    public AddItemScreen(string filePath, Action onBack)
    {
        InitializeComponent();
        _filePath = filePath;
        _onBack = onBack;
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        var item = BuildValidatedItem();
        if (item == null)
        {
            return;
        }

        if (TrySaveItem(item))
        {
            _onBack();
        }
    }

    private void OnBackClick(object? sender, RoutedEventArgs e)
    {
        _onBack();
    }

    private CatalogItem? BuildValidatedItem()
    {
        if (!TryReadTitle(out var title) ||
            !TryReadYear(out var year) ||
            !TryReadRating(out var rating))
        {
            return null;
        }

        ErrorText.Text = string.Empty;
        return new CatalogItem(title, year, rating);
    }

    private bool TryReadTitle(out string title)
    {
        title = (TitleTextBox.Text ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            ShowError("Podaj tytuł pozycji.");
            return false;
        }

        if (title.Contains(';') || title.Contains('\r') || title.Contains('\n'))
        {
            ShowError("Tytuł nie może zawierać średnika ani nowej linii.");
            return false;
        }

        return true;
    }

    private bool TryReadYear(out int year)
    {
        var text = (YearTextBox.Text ?? string.Empty).Trim();
        if (!int.TryParse(text, out year) || year < 1 || year > 9999)
        {
            ShowError("Podaj poprawny rok wydania (liczba całkowita).");
            return false;
        }

        return true;
    }

    private bool TryReadRating(out int rating)
    {
        var text = (RatingTextBox.Text ?? string.Empty).Trim();
        if (!int.TryParse(text, out rating) || rating < 1 || rating > 10)
        {
            ShowError("Ocena musi być liczbą całkowitą od 1 do 10.");
            return false;
        }

        return true;
    }

    private bool TrySaveItem(CatalogItem item)
    {
        try
        {
            AppendItemToFile(item);
            return true;
        }
        catch (IOException)
        {
            ShowError("Nie udało się zapisać pozycji do pliku.");
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            ShowError("Brak uprawnień do zapisu pliku danych.");
            return false;
        }
    }

    private void AppendItemToFile(CatalogItem item)
    {
        EnsureDirectoryExists();
        var prefix = NeedsLeadingNewLine() ? Environment.NewLine : string.Empty;
        var content = $"{prefix}{item.ToFileLine()}{Environment.NewLine}";
        File.AppendAllText(_filePath, content, new UTF8Encoding(false));
    }

    private void EnsureDirectoryExists()
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    private bool NeedsLeadingNewLine()
    {
        if (!File.Exists(_filePath))
        {
            return false;
        }

        var existing = File.ReadAllText(_filePath, Encoding.UTF8);
        return existing.Length > 0 && !existing.EndsWith('\n');
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
    }
}
