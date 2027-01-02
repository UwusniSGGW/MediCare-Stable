# MediCare — Specyfikacja interfejsu (IO) — v2.0

> Rewizja z 1.01.2027. Zmiany względem v1.x spisane w **Kalendarzu zmian** na końcu.
> Oznaaczenia ⚠️ = decyzja do potwierdzenia przez zespół.

---

### Definicje

##### Auth-KEY
Długość: N=32
Typ: string (liczba w b16)
Czas życia: ⚠️ 24 h (propozycja; po wygaśnięciu serwer zwraca `Unauthorized` i klient loguje się ponownie)
Generowanie: losowe 32 znaki hex, unikalne globalnie, przechowywane po stronie serwera (tabela `sessions` — do dodania w schemacie)

##### StatusCodeEnum (uint32)
| wartość | kod            | kiedy zwracany                                                  |
|---------|----------------|-----------------------------------------------------------------|
| 0       | OK             | operacja powiodła się                                           |
| 1       | Error          | błąd ogólny serwera (fallback)                                  |
| 2       | Unauthorized   | brak auth-key / nieprawidłowy / przedawniony / cudze zasoby     |
| 3       | NotFound       | zasób nie istnieje (skierowanie, placówka, lekarz, termin)      |
| 4       | ValidationError| dane wejściowe niepoprawne (PESEL, email, brakujące pola)       |
| 5       | Conflict       | termin zajęty, duplikat email/PESEL, skierowanie już wykorzystane |

##### RegionEnum (uint32)
Dzielnice Warszawy (zgodnie z tabelą `regions` w bazie i seedem):

| id | region        | id | region         |
|----|---------------|----|----------------|
| 1  | Ursynów       | 10 | Bielany        |
| 2  | Wilanów       | 11 | Białołęka      |
| 3  | Włochy        | 12 | Żoliborz       |
| 4  | Ursus         | 13 | Śródmieście    |
| 5  | Mokotów       | 14 | Praga Północ   |
| 6  | Wawer         | 15 | Praga Południe |
| 7  | Ochota        | 16 | Targówek       |
| 8  | Wola          | 17 | Rembertów      |
| 9  | Bemowo        | 18 | Wesoła         |

> Zmiana względem v1: było 0=Warszawa, 1=Radom, 2=Sosnowiec. Ustalone: MVP operuje na dzielnicach
> Warszawy (zgodnie z bazą). Inne miasta dodamy w kolejnych rewizjach. ⚠️

##### AppointmentStatusEnum (uint32)
| wartość | kod       | znaczenie                             |
|---------|-----------|---------------------------------------|
| 1       | Available | wolny termin — można zarezerwować     |
| 2       | Booked    | zarezerwowany przez pacjenta          |
| 3       | Cancelled | anulowany (wraca do puli lub nie — ⚠️)|
| 4       | Completed | odbyte wizyty                         |

##### DaneLekarzaStruct
Typ: dict/json

| nazwa       | typ    | uwagi                                  |
|-------------|--------|----------------------------------------|
| id          | int    | id lekarza w bazie                     |
| imie        | string |                                        |
| nazwisko    | string |                                        |
| specjalnosc | string | nazwa specjalności (np. Kardiologia)   |
| id_szpitala | int    | id placówki, w której przyjmuje (MVP)  |
| szpital     | string | nazwa placówki                         |

##### DanePlacowkiStruct
Typ: dict/json

| nazwa    | typ        | uwagi                                    |
|----------|------------|------------------------------------------|
| id       | int        |                                          |
| nazwa    | string     |                                          |
| adres    | string     |                                          |
| region   | RegionEnum |                                          |
| lekarze  | lista      | elementy: id int, imie, nazwisko, specjalnosc string |

##### RezerwacjaTerminuStruct
Typ: dict/json

| nazwa          | typ                    | uwagi                                       |
|----------------|------------------------|---------------------------------------------|
| id             | int                    | id terminu/wizyty                           |
| termin         | datetime               | `yyyy-MM-dd HH:mm`                          |
| id_lekarza     | int                    |                                             |
| lekarz         | string                 | „Imię Nazwisko"                             |
| id_placowki    | int                    |                                             |
| placowka       | string                 |                                             |
| specjalnosc    | string                 |                                             |
| status         | AppointmentStatusEnum  |                                             |
| skierowanie_id | int / null             | wymagane przy rezerwacji ze skierowaniem    |

### Ustalenia ogólne
- **Logowanie po adresie e-mail** (kolumna `login` nie istnieje — pole `login` w v1 usunięte).
- **Format dat**: `yyyy-MM-dd`; **format daty-godziny**: `yyyy-MM-dd HH:mm`.
- **`page` jest 0-based** (strona 0 = pierwsza porcja wyników), `count` ≥ 1.
- **PESEL jest niemutowalny** — nie występuje w operacji edycji danych; walidowany sumą kontrolną.
- **Hasło nigdy nie jest zwracane** w żadnej odpowiedzi API.
- **data_ur wynika z PESEL** — nie przesyłamy jej przy rejestracji/edycji (serwer wyciąga z numeru).

---

### Operacje

##### Logowanie użytkownika
In:
| param_name | type   | notes |
|------------|--------|-------|
| email      | string |       |
| haslo      | string |       |

Out:
| param_name | type          | notes                                   |
|------------|---------------|-----------------------------------------|
| auth_key   | string / null | null przy niepoprawnych danych (⚠️ alternatywa: Unauthorized + puste pole) |
| status_code| StatusCodeEnum|                                         |

##### Rejestracja użytkownika
In:
| param_name | type   | notes                          |
|------------|--------|--------------------------------|
| imie       | string |                                |
| nazwisko   | string |                                |
| email      | string | unikalny w całej bazie         |
| pesel      | string | 11 cyfr, walidacja sumy kontrolnej, unikalny |
| tel        | string |                                |
| haslo      | string | ⚠️ minimum 8 znaków (propozycja) |

Out:
| param_name  | type           | notes |
|-------------|----------------|-------|
| status_code | StatusCodeEnum | Conflict przy duplikacie email/PESEL, ValidationError przy złym PESEL |

##### Edycja danych użytkownika
PESEL i data urodzenia są niemutowalne. Hasło zmienia się tylko, gdy pole `haslo` jest niepuste.

In:
| param_name | type   | notes                    |
|------------|--------|--------------------------|
| auth_key   | string |                          |
| imie       | string |                          |
| nazwisko   | string |                          |
| email      | string | unikalny                 |
| tel        | string |                          |
| haslo      | string | puste = bez zmiany hasła |

Out:
| param_name  | type           | notes |
|-------------|----------------|-------|
| status_code | StatusCodeEnum |       |

##### Wyloguj
In:
| param_name | type   | notes |
|------------|--------|-------|
| auth_key   | string |       |

Out:
| param_name  | type           | notes | 
|-------------|----------------|-------|
| status_code | StatusCodeEnum | serwer usuwa sesję |

##### Pobierz dane użytkownika
In:
| param_name | type   | notes |
|------------|--------|-------|
| auth_key   | string |       |

Out:
| param_name  | type           | notes |
|-------------|----------------|-------|
| status_code | StatusCodeEnum |       |
| imie        | string         |       |
| nazwisko    | string         |       |
| email       | string         |       |
| pesel       | string         |       |
| tel         | string         |       |

> Zmiana v2: usunięto `haslo` z odpowiedzi (bezpieczeństwo) oraz `login` (logowanie po email).

##### Pobierz id skierowań użytkownika
In:
| param_name | type   | notes                    |
|------------|--------|--------------------------|
| auth_key   | string |                          |
| page       | int    | 0-based (0 = od początku)|
| count      | int    | liczba elementów         |

Out:
| param_name  | type           | notes |
|-------------|----------------|-------|
| status_code | StatusCodeEnum |       |
| id_s        | [int]          | lista id skierowań pacjenta |

##### Pobierz dane o skierowaniu
In:
| param_name | type   | notes |
|------------|--------|-------|
| auth_key   | string |       |
| id         | int    |       |

Out:
| param_name      | type           | notes |
|-----------------|----------------|-------|
| status_code     | StatusCodeEnum |       |
| id              | int            |       |
| nr_skierowania  | string         | format: 3 litery specjalizacji + 6 cyfr (np. kar123456) |
| specjalnosc     | string         |       |
| data_wystawienia| date           | `yyyy-MM-dd` |
| czy_wykorzystane| bool           |       |

##### Rejestracja skierowania
> Numer skierowania **nadaje lekarz** (na papierze/systemie lekarza) i pacjent podaje go przy rejestracji.
> Backend waliduje: format `^[a-z]{3}[0-9]{6}$` + zgodność prefiksu ze specjalizacją + unikalność w bazie.
> Przykłady: `kar123456` (Kardiologia), `der765432` (Dermatologia), `ort234567` (Ortopedia), `neu345678` (Neurologia).
> Duplikat numeru → `Conflict`.

In:
| param_name      | type   | notes                                            |
|-----------------|--------|--------------------------------------------------|
| auth_key        | string |                                                  |
| nr_skierowania  | string | format: 3 litery specjalizacji + 6 cyfr          |
| id_specjalnosci | int    | prefiks numeru musi zgadzać się ze specjalizacją |

Out:
| param_name       | type           | notes |
|------------------|----------------|-------|
| status_code      | StatusCodeEnum | ValidationError (format/prefiks), Conflict (duplikat) |
| id               | int            |       |
| nr_skierowania   | string         |       |
| specjalnosc      | string         |       |
| data_wystawienia | date           |       |
| czy_wykorzystane | bool           | zawsze false przy rejestracji |

##### Wyszukiwanie terminów
Zwraca wyłącznie terminy o statusie `Available`. Wszystkie filtry opcjonalne; brak dat = najbliższe 7 dni.

In:
| param_name      | type   | notes                  |
|-----------------|--------|------------------------|
| auth_key        | string |                        |
| id_specjalnosci | int    | opcjonalny             |
| id_placowki     | int    | opcjonalny             |
| id_lekarza      | int    | opcjonalny             |
| data_od         | date   | opcjonalna (yyyy-MM-dd)|
| data_do         | date   | opcjonalna (yyyy-MM-dd)|

Out:
| param_name  | type                       | notes |
|-------------|----------------------------|-------|
| status_code | StatusCodeEnum             |       |
| terminy     | lista[RezerwacjaTerminuStruct] | tylko status Available |

##### Zarezerwuj termin
Rezerwacja = transakcja: termin musi być w statusie `Available`; w innym wypadku serwer zwraca `Conflict`.

In:
| param_name      | type      | notes                          |
|-----------------|-----------|--------------------------------|
| auth_key        | string    |                                |
| id_terminu      | int       |                                |
| id_skierowania  | int / null| opcjonalne przy MVP            |

Out:
| param_name  | type                    | notes |
|-------------|-------------------------|-------|
| status_code | StatusCodeEnum          | Conflict, gdy zajęty |
| termin      | RezerwacjaTerminuStruct | w statusie Booked    |

##### Anuluj wizytę (NOWA)
Tylko właściciel wizyty. `Booked` → `Cancelled`.

In:
| param_name | type   | notes |
|------------|--------|-------|
| auth_key   | string |       |
| id_terminu | int    |       |

Out:
| param_name  | type           | notes |
|-------------|----------------|-------|
| status_code | StatusCodeEnum |       |

##### Pobierz dane placówki
In:
| param_name  | type   | notes |
|-------------|--------|-------|
| auth_key    | string |       |
| id_placowki | int    | (v1 miało string — poprawione na int) |

Out:
| param_name  | type               | notes |
|-------------|--------------------|-------|
| status_code | StatusCodeEnum     |       |
| placowka    | DanePlacowkiStruct |       |

##### Pobierz dane lekarza
In:
| param_name | type   | notes |
|------------|--------|-------|
| auth_key   | string |       |
| id_lekarza | int    | (v1 miało string — poprawione na int) |

Out:
| param_name  | type              | notes |
|-------------|-------------------|-------|
| status_code | StatusCodeEnum    |       |
| lekarz      | DaneLekarzaStruct |       |

---

### Kalendarz zmian

**v2.0 (1.01.2027)**
- Usunięto `haslo` z odpowiedzi „Pobierz dane użytkownika" (bezpieczeństwo).
- Usunięto `login` — logowanie i rejestracja po adresie e-mail.
- Usunięto `pesel`/`data_ur` z edycji — PESEL niemutowalny, data urodzenia wynika z PESEL.
- `LocationEnum` → `RegionEnum` (18 dzielnic Warszawy, zgodnie z bazą).
- StatusCodeEnum rozpisany do 6 wartości z opisem użycia.
- Zdefiniowano struktury: DaneLekarzaStruct, DanePlacowkiStruct, RezerwacjaTerminuStruct.
- Rejestracja skierowania: `nr_skierowania` nadaje lekarz i jest WYMAGANY — format: 3 litery specjalizacji + 6 cyfr (np. kar123456), walidowany przez backend (format + prefiks = specjalizacja), unikalny w bazie (kolumna w tabeli referrals).
- Dodano operacje: Wyszukiwanie terminów (pełna definicja), Zarezerwuj termin (pełna definicja), Anuluj wizytę.
- Ustalenia ogólne: formaty dat, page 0-based, hasło nigdy w odpowiedziach API.
- Typy `id_placowki`/`id_lekarza`: string → int.

**v1.x**
- Pierwotna wersja operacji.
