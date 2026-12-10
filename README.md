# Katalog — Zadanie 3.3

Aplikacja okienkowa w Avalonia (.NET 10) realizująca katalog zbioru na trzech ekranach przełączanych w jednym oknie (`MainWindow`), z danymi zapisywanymi w pliku `katalog/dane/pozycje.txt` (`tytuł;rok;ocena`, UTF-8):

1. **Lista pozycji** (`MainWindow.axaml` / `MainWindow.axaml.cs`) — wczytywanie i wyświetlanie pozycji, odświeżanie listy oraz przycisk **Policz** (`OnCountClick`, etap „Własną ręką: zdarzenie”).
2. **Szczegóły pozycji** (`ItemDetailsScreen.axaml` / `ItemDetailsScreen.axaml.cs`) — podgląd tytułu, roku wydania i oceny wybranej pozycji oraz powrót do listy.
3. **Formularz dodawania** (`AddItemScreen.axaml` / `AddItemScreen.axaml.cs`) — walidacja danych, dopisywanie nowej pozycji do `dane/pozycje.txt` (UTF-8) i powrót do zaktualizowanej listy.

## Uruchomienie

```powershell
cd katalog
dotnet run
```

## Sprawdzanie reguł `AGENTS.md` w świeżych sesjach

- **Liczba złamanych reguł przy pierwszym sprawdzeniu świeżą sesją (drugi ekran — szczegóły):** **1** (z 8 reguł)
  - Naruszona/nieprecyzyjna reguła: *„Krótkie metody: jedna rzecz, jedna metoda”* — w metodzie `OpenSelectedItemDetails` połączono walidację zaznaczenia z ustawieniem komunikatu błędu i nawigacją, a sam zapis reguły nie miał obiektywnego progu możliwego do sprawdzenia w diffie.
  - Na tej podstawie przepisano [AGENTS.md](AGENTS.md) w osobnym commicie: doprecyzowano limit długości metody (`nie przekraczać 20 linii`), wskazano wprost plik `katalog.csproj` przy zakazie dodatkowych bibliotek, rozszerzono regułę o zapis do `dane/pozycje.txt` oraz dopisano mechanizm przełączania ekranów w jednym oknie (`ShowSubScreen` / `ShowListScreen`).
- **Liczba złamanych reguł przy ostatnim sprawdzeniu świeżą sesją (trzeci ekran — formularz dodawania):** **0** (z 8 reguł)
  - Wszystkie metody w `AddItemScreen.axaml.cs` wykonują jedno zadanie i mieszczą się w limicie 20 linii, zapis trafia w UTF-8 do `dane/pozycje.txt` w formacie `tytuł;rok;ocena`, nie dodano żadnych pakietów do `katalog.csproj`, nie użyto data bindingu, a w `MainWindow` wprowadzono wyłącznie minimalne podpięcie nowego ekranu.

## Plik reguł projektu w dokumentacji mojego edytora (Google Antigravity)

- **Nazwa pliku z zasadami projektu:** `AGENTS.md` lub `GEMINI.md` (opcjonalnie również modularne pliki `.md` z nagłówkiem YAML `trigger` w katalogu `.agents/rules/`).
- **Gdzie musi leżeć:**
  - w katalogu roboczym (workspace) lub w dowolnym katalogu nadrzędnym aż do korzenia repozytorium: `<katalog>/AGENTS.md`, `<katalog>/GEMINI.md`, `<katalog>/.agents/AGENTS.md`, `<katalog>/.agents/GEMINI.md` albo `<katalog>/.agents/rules/*.md` (obsługiwana jest także starsza ścieżka `.agent/rules/*.md`),
  - globalnie dla wszystkich projektów: `~/.gemini/AGENTS.md`, `~/.gemini/GEMINI.md`, `~/.gemini/config/AGENTS.md`, `~/.gemini/config/GEMINI.md` lub `~/.gemini/config/rules/*.md`.
- **Czy czyta `AGENTS.md`:** **Tak** — natywnie i automatycznie; cały plik traktowany jest jako zwykły Markdown bez frontmattera YAML i jest zawsze aktywny (`always_on`) w obrębie swojego katalogu.
- **Źródło (dokumentacja):** https://antigravity.google/docs/rules-workflows
- **Data sprawdzenia:** `2026-12-10`
