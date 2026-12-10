# Katalog — zasady projektu

- Interfejs po polsku; nazwy plików, klas, pól i metod po angielsku.
- Jeden ekran to jeden plik `.axaml` i jeden plik `.axaml.cs`; ekrany przełączamy w jednym oknie `MainWindow` przez `ShowSubScreen` / `ShowListScreen`.
- Nie dodawaj do `katalog.csproj` żadnych pakietów ani bibliotek spoza szablonu.
- Dane wczytujemy i zapisujemy wyłącznie w pliku `dane/pozycje.txt` (UTF-8), w formacie `tytuł;rok;ocena`.
- Wszystkie pliki projektu zapisuj w kodowaniu UTF-8.
- Nie modyfikuj plików ani funkcji, o które nie było prośby (poza podpięciem nowego ekranu w `MainWindow`).
- Metoda ma robić jedną rzecz i nie przekraczać 20 linii.
- Bez data bindingu (`{Binding ...}`) — logika ekranu wprost w kodzie `.axaml.cs`.
