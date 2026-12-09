# MediCare-Stable
Główne repozytorium zawierające stabilną wersję oprogramowania

# Polityka pisania kodu
Jak który mi spróbuje zpushować na main-a bez konsultacji ze mną to zabiję.
Pull requesty wykonujemy z własnych forków repozytorium.


# Sekcja Frontend

Frontend piszemy w czystym HTML/CSS/JavaScript, bez frameworków i bez build-tools.
Każdy plik `.html` otwiera się bezpośrednio w przeglądarce, więc wystarczy sklonować repo i działa.

## Struktura

frontend/
├── index.html              # strona główna + linki do wszystkich widoków
├── strony/
│   ├── logowanie.html      # logowanie
│   ├── rejestracja.html    # rejestracja pacjenta
│   ├── reset-hasla.html    # odzyskiwanie hasła
│   ├── panel.html          # panel użytkownika (dane + skierowania)
│   ├── skierowanie.html    # dodanie numeru skierowania
│   ├── wyszukiwanie.html   # wyszukiwanie terminów (lokalizacja + daty + skierowanie)
│   └── terminy.html        # lista terminów i rezerwacja wizyty
├── css/style.css           # wspólny styl dla całego frontendu
└── js/
    ├── mock-api.js         # dane testowe, DODANE PÓŹNIEJ (ten sam kształt co API backendu)
    └── wspolne.js          # nawigacja, auth key/ciasteczko, wspólne renderowanie

Strony w `strony/` to na razie szkielet z linkami, nie gotowe widoki. Wasza robota
to wypełnić je formularzami, listami i wyglądem.

## Jak pracujemy

- Commitujemy bezpośrednio do brancha `frontend`. Bez forków, bez feature branchy.
- Merge `frontend` → `main` robi tylko lead frontendu.
- Jedna rzecz na commit: jeden widok albo jedna poprawka, żeby dało się to przejrzeć.
- Nie commitujemy, jeśli strona się nie otwiera. Jak coś zepsułeś, napraw albo cofnij (git revert) od razu.

## Zasady

- Nowa podstrona = nowy plik w `strony/` + link z nawigacji.
- Kolory, font i odstępy bierzemy ze zmiennych w `css/style.css` (`:root`), nie hardkodujemy wartości.
- Dane testowe (`mock-api.js`) zostaną dodane później. Umowa z backendem: rejestracja → int
  (0 = git, 1+ = kod błędu), logowanie → int (wartość ciasteczka) lub null, wyloguj → true/false,
  wyszukiwanie terminów → posortowana lista (najbliższe → najdalsze). Gdy backend (ASP.NET)
  będzie gotowy, podmieniamy tylko wywołania.
- Style tylko w `css/style.css`.

## Uruchomienie

Otwórz `frontend/index.html` w przeglądarce, tyle.
