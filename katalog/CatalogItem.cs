using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace katalog;

public class CatalogItem
{
    public string Title { get; }
    public int Year { get; }
    public int Rating { get; }

    public CatalogItem(string title, int year, int rating)
    {
        Title = title;
        Year = year;
        Rating = rating;
    }

    public string ToDisplayText()
    {
        return $"{Title} ({Year}) — ocena: {Rating}/10";
    }

    public string ToFileLine()
    {
        return $"{Title};{Year};{Rating}";
    }

    public static CatalogItem? ParseLine(string line)
    {
        var parts = line.Split(';');
        if (parts.Length != 3)
        {
            return null;
        }

        var title = parts[0].Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            return null;
        }

        if (!int.TryParse(parts[1].Trim(), out var year) ||
            !int.TryParse(parts[2].Trim(), out var rating))
        {
            return null;
        }

        return new CatalogItem(title, year, rating);
    }

    public static List<CatalogItem> LoadAll(string filePath)
    {
        var items = new List<CatalogItem>();
        if (!File.Exists(filePath))
        {
            return items;
        }

        var lines = File.ReadAllLines(filePath, Encoding.UTF8);
        foreach (var line in lines)
        {
            var item = ParseLine(line);
            if (item != null)
            {
                items.Add(item);
            }
        }

        return items;
    }
}
