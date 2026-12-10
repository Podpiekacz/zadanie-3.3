using System.Collections.Generic;
using System.IO;
using Avalonia.Controls;
using Avalonia.Input;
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

        UpdateDetailsButtonState();
    }

    private CatalogItem? GetSelectedItem()
    {
        var index = ItemsListBox.SelectedIndex;
        if (index < 0 || index >= _items.Count)
        {
            return null;
        }

        return _items[index];
    }

    private void UpdateDetailsButtonState()
    {
        DetailsButton.IsEnabled = GetSelectedItem() != null;
    }

    private void OpenSelectedItemDetails()
    {
        var selectedItem = GetSelectedItem();
        if (selectedItem == null)
        {
            StatusText.Text = "Wybierz pozycję z listy, aby zobaczyć szczegóły.";
            return;
        }

        var detailsScreen = new ItemDetailsScreen(selectedItem, ShowListScreen);
        ShowSubScreen(detailsScreen);
    }

    private void OnAddClick(object? sender, RoutedEventArgs e)
    {
        var addScreen = new AddItemScreen(DataFilePath, ShowListScreen);
        ShowSubScreen(addScreen);
    }

    private void OnRefreshClick(object? sender, RoutedEventArgs e)
    {
        LoadItems();
    }

    private void OnDetailsClick(object? sender, RoutedEventArgs e)
    {
        OpenSelectedItemDetails();
    }

    private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        UpdateDetailsButtonState();
    }

    private void OnItemDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (GetSelectedItem() != null)
        {
            OpenSelectedItemDetails();
        }
    }

    private void OnCountClick(object? sender, RoutedEventArgs e)
    {
        var lines = File.ReadAllLines("dane/pozycje.txt");
        CountText.Text = $"Pozycji w pliku: {lines.Length}";
    }
}
