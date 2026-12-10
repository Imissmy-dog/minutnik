**Data:** 2026-12-10  
**Narzędzie / model:** Antigravity — Gemini 4 Hydrogen (High)

---

## Cztery liczby z lekcji

### 1. Liczba tokenów — pierwsza wiadomość po polsku
**Treść wiadomości:**
> Zbuduj minutnik w tym projekcie Avalonia. Ma odmierzać 25 minut pracy, potem 5 minut przerwy, i liczyć skończone cykle. Obie długości mają być do zmiany w oknie. Jeden przycisk start/pauza, drugi reset. Czas widoczny jako mm:ss, licznik cykli widoczny obok. Po skończonej pracy przerwa ma ruszyć sama. Interfejs po polsku, nazwy w kodzie po angielsku, bez dodatkowych bibliotek. Cała logika wprost w pliku MainWindow.axaml.cs, bez osobnych klas pośredniczących.

* **Wynik:** brak dokładnej liczby tokenów — narzędzie *The Tokenizer Playground* (https://huggingface.co/spaces/Xenova/the-tokenizer-playground) nie było uruchomione w przeglądarce z poziomu tej sesji.

### 2. Liczba tokenów — pierwsza wiadomość po angielsku
**Treść wiadomości:**
> Build a timer in this Avalonia project. It should count 25 minutes of work, then 5 minutes of break, and count completed cycles. Both durations should be editable in the window. One start/pause button, a second reset button. Time displayed as mm:ss, cycle counter visible next to it. After work finishes, the break should start automatically. UI in Polish, names in code in English, no additional libraries. All logic directly in MainWindow.axaml.cs, without separate intermediary classes.

* **Wynik:** brak dokładnej liczby tokenów — narzędzie *The Tokenizer Playground* (https://huggingface.co/spaces/Xenova/the-tokenizer-playground) nie było uruchomione w przeglądarce z poziomu tej sesji.

### 3. Okno kontekstu modelu (`Gemini 4 Hydrogen`)
* **Wartość:** **1 048 576 tokenów**
* **Link:** [Google AI Studio — Models](https://aistudio.google.com/docs/models) (przekierowanie z https://ai.google.dev/gemini-api/docs/models)

### 4. Maksymalna długość odpowiedzi modelu (`Gemini 4 Hydrogen`)
* **Wartość:** **65 536 tokenów** (domyślny limit synchroniczny; przy trybie długiego dekodowania w tle / kontynuacji do 1 048 576 tokenów pomniejszonych o tokeny wejścia)
* **Link:** [Google AI Studio — Models](https://aistudio.google.com/docs/models)

---

## Wynik próby wpisania `25,5` oraz `25.5` w pole długości

1. **Wpisanie `25,5`:**
   * `double.TryParse` w kulturze `pl-PL` rozpoznaje przecinek jako separator dziesiętny (`25.5` minuty = `1530` sekund).
   * Wyświetlacz zegara pokazuje **`25:30`**, pole błędu pozostaje puste i minutnik może wystartować.

2. **Wpisanie `25.5`:**
   * `double.TryParse` w kulturze `pl-PL` odrzuca kropkę (`false`).
   * Aplikacja nie zamyka się — wyświetla komunikat **`Nieprawidłowa wartość minut.`** (oraz **`Podaj poprawną dodatnią liczbę minut.`** po kliknięciu `Start`), a czas nie jest nadpisywany.
