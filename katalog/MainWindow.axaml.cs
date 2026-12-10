using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class MainWindow : Window
{
    public const string DataFilePath = "dane/pozycje.txt";
    private List<CatalogItem> _items = new();

    public MainWindow()
    {
        InitializeComponent();
        LoadItems();
    }

    public void ShowListScreen()
    {
        SubScreenHost.Content = null;
        SubScreenHost.IsVisible = false;
        ListScreen.IsVisible = true;
        LoadItems();
    }

    public void ShowSubScreen(Control screen)
    {
        ListScreen.IsVisible = false;
        SubScreenHost.Content = screen;
        SubScreenHost.IsVisible = true;
    }

    private void LoadItems()
    {
        _items = CatalogItem.LoadAll(DataFilePath);
        ItemsListBox.Items.Clear();

        foreach (var item in _items)
        {
            ItemsListBox.Items.Add(item.ToDisplayText());
        }

        StatusText.Text = _items.Count == 0
            ? "Brak pozycji w pliku dane/pozycje.txt."
            : $"Wczytano pozycji: {_items.Count}";
    }

    private void OnRefreshClick(object? sender, RoutedEventArgs e)
    {
        LoadItems();
    }
}
