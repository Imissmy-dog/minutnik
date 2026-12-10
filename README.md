# Minutnik (Zadanie 3.1 — Budowa 1)

**Autor:** Weronika Zarzycka  
**Klasa:** 4ta  
**Data:** 2026-12-10  
**Narzędzie / model:** Antigravity — Gemini 4 Hydrogen (High)

---

## Zasady zrealizowane w aplikacji

1. Praca domyślnie **25 minut**, przerwa **5 minut**, obie wartości do zmiany w oknie (`WorkMinutesBox`, `BreakMinutesBox`).
2. Jeden przycisk **Start / Pauza** (`StartPauseButton`), drugi **Reset** (`ResetButton`).
3. Widoczny licznik skończonych cykli (`CyclesText`) oraz lista historii cykli (`HistoryList` z wpisami `HH:mm - cykl N`).
4. Po skończonej pracy przerwa startuje automatycznie.
5. Czas wyświetlany w formacie `mm:ss` (`TimerText`).
6. Interfejs użytkownika po polsku, nazwy identyfikatorów w kodzie po angielsku.
7. Brak dodatkowych bibliotek — cała logika znajduje się bezpośrednio w `MainWindow.axaml.cs` przy użyciu `DispatcherTimer`.

---

## Cztery liczby z lekcji (stan na 2026-12-10)

### 1. Liczba tokenów — pierwsza wiadomość po polsku
**Treść wiadomości:**
> Zbuduj minutnik w tym projekcie Avalonia. Ma odmierzać 25 minut pracy, potem 5 minut przerwy, i liczyć skończone cykle. Obie długości mają być do zmiany w oknie. Jeden przycisk start/pauza, drugi reset. Czas widoczny jako mm:ss, licznik cykli widoczny obok. Po skończonej pracy przerwa ma ruszyć sama. Interfejs po polsku, nazwy w kodzie po angielsku, bez dodatkowych bibliotek. Cała logika wprost w pliku MainWindow.axaml.cs, bez osobnych klas pośredniczących.

* **Długość tekstu:** 461 znaków, 68 słów.
* **Dokładna liczba tokenów w narzędziu *The Tokenizer Playground* (Xenova):** **brak dokładnego odczytu w sesji** (aplikacja pod adresem https://huggingface.co/spaces/Xenova/the-tokenizer-playground wymaga uruchomienia interaktywnego w przeglądarce; w środowisku wiersza poleceń bez przeglądarki nie została zmierzona).

### 2. Liczba tokenów — pierwsza wiadomość po angielsku
**Treść wiadomości:**
> Build a timer in this Avalonia project. It should count 25 minutes of work, then 5 minutes of break, and count completed cycles. Both durations should be editable in the window. One start/pause button, a second reset button. Time displayed as mm:ss, cycle counter visible next to it. After work finishes, the break should start automatically. UI in Polish, names in code in English, no additional libraries. All logic directly in MainWindow.axaml.cs, without separate intermediary classes.

* **Długość tekstu:** 489 znaków, 76 słów.
* **Dokładna liczba tokenów w narzędziu *The Tokenizer Playground* (Xenova):** **brak dokładnego odczytu w sesji** (wymaga wklejenia tekstu bezpośrednio w przeglądarce pod adresem https://huggingface.co/spaces/Xenova/the-tokenizer-playground).

### 3. Okno kontekstu modelu (`Gemini 4 Hydrogen`)
* **Wartość:** **1 048 576 tokenów** (1M tokenów — zunifikowane okno współdzielone między dane wejściowe, myślenie oraz odpowiedź modelu).
* **Data sprawdzenia:** 2026-12-10
* **Źródło:** [Google AI Studio — Models](https://aistudio.google.com/docs/models) (przekierowanie z https://ai.google.dev/gemini-api/docs/models)

### 4. Maksymalna długość odpowiedzi modelu (`Gemini 4 Hydrogen`)
* **Wartość:** **65 536 tokenów** (domyślny limit synchroniczny dla pojedynczej odpowiedzi; przy trybie długiego dekodowania w tle / kontynuacji do 1 048 576 tokenów pomniejszonych o tokeny wejścia).
* **Data sprawdzenia:** 2026-12-10
* **Źródło:** [Google AI Studio — Models](https://aistudio.google.com/docs/models)

---

## Wynik próby wpisania `25,5` oraz `25.5` w pole długości

Test wykonany w środowisku uruchomieniowym .NET 9 na systemie z ustawieniami regionalnymi `pl-PL` dla metody `double.TryParse` zastosowanej w `MainWindow.axaml.cs`:

1. **Wpisanie `25,5` (przecinek jako separator dziesiętny):**
   * `double.TryParse` rozpoznaje wartość poprawnie jako `25.5` minuty (ponieważ w kulturze `pl-PL` separatorem dziesiętnym jest przecinek).
   * Czas przeliczany jest na `1530` sekund, a wyświetlacz zegara pokazuje **`25:30`**.
   * Pole komunikatu błędu (`StatusText`) pozostaje puste i minutnik może wystartować.

2. **Wpisanie `25.5` (kropka jako separator dziesiętny):**
   * `double.TryParse` w kulturze `pl-PL` zwraca `false` (kropka nie jest akceptowanym separatorem dziesiętnym).
   * Aplikacja **nie ulega awarii**: pod paskiem trybu pojawia się komunikat walidacji **`Nieprawidłowa wartość minut.`** (oraz **`Podaj poprawną dodatnią liczbę minut.`** przy próbie uruchomienia przyciskiem `Start`).
   * Czas na zegarze nie zostaje nadpisany błędną wartością.
