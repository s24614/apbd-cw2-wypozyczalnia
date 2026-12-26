# WypozyczalniaSprzetu

Aplikacja konsolowa w C# (net10.0) odwzorowująca **uczelnianą wypożyczalnię sprzętu** —
ćwiczenie 2 przedmiotu *Aplikacje baz danych (APBD)*.

System pozwala na rejestrowanie sprzętu różnych typów, wypożyczanie go użytkownikom,
zwroty z automatycznym naliczaniem kary za opóźnienie, kontrolę dostępności oraz
generowanie raportów. Równe znaczenie co działaniu ma tu **struktura kodu**: podział
odpowiedzialności, kohezja klas i ograniczanie sprzężenia.

---

## Wymagania środowiska

- .NET SDK **10.0** (domyślny dla środowiska). Rozwiązanie celuje w `net10.0`.
- Nie są potrzebne SQL Server / Docker — stan trzymany jest w pamięci, a opcjonalnie
  w pliku JSON.

## Uruchomienie

```bash
cd WypozyczalniaSprzetu
dotnet run              # automatyczny scenariusz demonstracyjny (bez żadnego wejścia)
dotnet run -- --menu    # pełne interaktywne menu tekstowe
dotnet run -- --help    # pomoc
```

`dotnet build` kończy się bez błędów i bez ostrzeżeń.

### Scenariusz demonstracyjny (`dotnet run`)

Wykonuje kolejno 7 wymaganych kroków (plus opcjonalny krok 8 z zapisem/odczytem JSON):

1. Dodanie 4 egzemplarzy sprzętu różnych typów (laptop ×2, projektor, aparat) +
   lista całego sprzętu i lista tylko dostępnego.
2. Dodanie użytkowników dwóch typów (2 studentów, 1 pracownik).
3. Poprawne wypożyczenie (student, laptop na 3 dni).
4. Próby **niepoprawnych** operacji:
   - wypożyczenie sprzętu oznaczonego jako niedostępny (uszkodzenie) → zablokowane,
   - przekroczenie limitu aktywnych wypożyczeń studenta (2) → zablokowane.
5. Zwrot w terminie (kara 0,00 zł).
6. Zwrot opóźniony o 2 dni → naliczona kara **30,00 zł**.
7. Raport końcowy o stanie wypożyczalni (liczniki + lista przeterminowanych).
8. *(opcja)* Zapis stanu do `stan_wypozyczalni.json` i odczyt do nowej instancji.

### Menu interaktywne (`dotnet run -- --menu`)

Pełne menu tekstowe z 12 pozycjami (dodawanie, listy, wypożyczenie, zwrot,
oznaczenie niedostępności, raporty z filtrami, zapis/odczyt JSON).

---

## Struktura projektu

```
WypozyczalniaSprzetu/
├── Program.cs                 # chudy punkt wejścia: tylko parsowanie argumentów
├── WypozyczalniaApp.cs        # korzeń kompozycji — składa implementacje w całość
├── Domain/                    # model domeny (zerowe zależności od reszty)
│   ├── Equipment.cs           #   abstrakcyjna klasa bazowa sprzętu
│   ├── Laptop.cs / Projector.cs / Camera.cs
│   ├── EquipmentStatus.cs
│   ├── User.cs                #   abstrakcyjna klasa bazowa użytkownika
│   ├── Student.cs / Employee.cs
│   ├── UserType.cs
│   └── Rental.cs              #   wypożyczenie (kto, co, kiedy, jak długo, zwrot, kara)
├── Exceptions/                # jawna obsługa niepowodzeń
│   ├── DomainException.cs
│   ├── EquipmentNotAvailableException.cs
│   ├── RentalLimitExceededException.cs
│   └── EntityNotFoundException.cs
├── BusinessRules/             # JEDNO miejsce na reguły biznesowe
│   ├── LateFeePolicy.cs       #   reguła naliczania kary za opóźnienie
│   └── RentalLimits.cs        #   limity aktywnych wypożyczeń per typ użytkownika
├── Factories/                 # nadawanie id + tworzenie obiektów
│   ├── IdGenerator.cs
│   ├── EquipmentFactory.cs
│   └── UserFactory.cs
├── Stores/                    # przechowywanie (in-memory), tylko dodawanie/zapytania
│   ├── IEquipmentStore.cs / EquipmentStore.cs
│   ├── IUserStore.cs / UserStore.cs
│   └── IRentalStore.cs / RentalStore.cs
├── Services/                  # logika biznesowa
│   ├── Clock.cs               #   IClock + SystemClock + FakeClock
│   ├── RentalService.cs       #   operacje modyfikujące stan
│   └── ReportService.cs       #   operacje odczytowo-raportowe
├── Persistence/               # trwałość (opcja "dla chętnych")
│   └── JsonStateStore.cs      #   zapis/odczyt JSON przez DTO
└── Ui/                        # warstwa konsolowa
    ├── ConsoleOutput.cs       #   wspólne formatowanie wydruku
    ├── DemoScenario.cs        #   automatyczny scenariusz demo
    └── InteractiveMenu.cs     #   interaktywne menu
```

---

## Uzasadnienie decyzji projektowych

### 1. Podział na warstwy i jedno miejsce odpowiedzialności

Kod jest podzielony tak, że każda klasa ma **jedną wyraźną odpowiedzialność**, a
warstwy zależą tylko od tego, czego realnie potrzebują:

- **`Domain/`** — czysty model danych + niezmienniki. `Equipment` sam pilnuje
  poprawnych przejść statusu (`MarkInUse` / `MarkUnavailable` / `MarkAvailable`),
  `Rental` sam obsługuje fakt zwrotu (`CompleteReturn`). Model **nie importuje**
  żadnej innej warstwy (nie wie o serwisach, sklepach ani UI). To klucz do niskiego
  sprzężenia: reguły typu „nie można oznaczyć wypożyczonego sprzętu jako
  niedostępnego" siedzą w obiekcie, który opisują.
- **`Services/RentalService.cs`** — jedyne miejsce, w którym realizowane są operacje
  *modyfikujące* stan (dodawanie, wypożyczanie, zwrot, oznaczanie niedostępności).
  To tu egzekwowane są reguły biznesowe.
- **`Services/ReportService.cs`** — jedyne miejsce z operacjami *odczytowymi*.
  Deliberately nie zależę od `RentalService`, tylko od warstwy przechowywania
  (`Stores`), więc generowanie raportu nie jest sprzężone z logiką wypożyczeń.
- **`Stores/`** — wyłącznie przechowywanie i wyszukiwanie (dodawanie, `GetById`,
  zapytania). Żadnej logiki biznesowej. Dzięki temu łatwo podmienić je później na
  prawdziwą bazę danych, nie ruszając serwisów.
- **`Ui/`** — zbiera dane od użytkownika i wyświetla wynik. Nie zna reguł
  biznesowych — po prostu wywołuje serwis i pokazuje `Success`/`Blocked`.
- **`Program.cs`** — celowo „chudy": parsuje argumenty i deleguje do `Ui`.
  Cała logika jest poza nim.
- **`WypozyczalniaApp.cs`** — korzeń kompozycji (composition root): jedyny punkt,
  w którym konkretne implementacje sklepu, fabryk, zegara i serwisów są ze sobą
  składane. Reszta kodu zależy od abstrakcji, a nie od tej klasy.

### 2. Kohezja — reguły biznesowe w jednym miejscu

Najważniejsza praktyka z treści zadania: *jeśli reguła może się zmieniać, nie zaszywaj
jej w pięciu miejscach*. Dlatego:

- **`BusinessRules/LateFeePolicy.cs`** — jedyne miejsce z regułą kary
  (15 zł/dzień, 12 h okresu łaski, sufit 30 dni). Zmiana stawki = zmiana jednej
  wartości w konstruktorze `Default`. Logika wypożyczeń nie zawiera żadnego `if`
  dotyczącego kwoty.
- **`BusinessRules/RentalLimits.cs`** — jedyne miejsce z limitami (student 2,
  pracownik 5). Sam serwis wypożyczeń jedynie pyta `RentalLimits.GetLimit(typ)`.

Obie klasy mają wąski, dobrze nazwany interfejs (`ComputePenalty`, `GetLimit`) —
czytelnik od razu widzi, *kto* odpowiada za daną decyzję.

### 3. Coupling — zależności przez abstrakcje

- Serwisy przyjmują **interfejsy** (`IEquipmentStore`, `IUserStore`, `IRentalStore`,
  `IClock`, `LateFeePolicy`), a nie konkretne klasy. Korzeń kompozycji decyduje, co
  wstrzykuje. To klasyczny DIP w praktyce: zmiana implementacji (np. in-memory →
  baza danych) nie wymaga dotykania `RentalService`.
- **`IClock`** rozdziela logikę od zegara systemowego. Dzięki temu:
  (a) scenariusz demo symuluje upływ czasu (`FakeClock.Advance`) zamiast naprawdę
  czekać, (b) reguły terminowość/kara da się przetestować deterministycznie.
  `RentalService` nigdy nie woła `DateTime.Now` bezpośrednio.
- **`Persistence/JsonStateStore.cs`** nie serializuje grafu obiektów, tylko płaskie
  DTO z identyfikatorami i na odczycie **przypinanie powiązań po id**. To celowa
  decyzja: API System.Text.Json do śledzenia referencji zmieniło się w .NET 10
  (publiczne `JsonReferenceHandler.Preserve` stało się typem wewnętrznym). Javne
  powiązania przez id są stabilne między wersjami, łatwe do przetestowania i nie
  ukrywają struktury danych.

### 4. Dziedziczenie tylko tam, gdzie wynika z modelu

- `Equipment` (abstrakcyjna) → `Laptop`, `Projector`, `Camera` — klasyczny *is-a*:
  każdy to sprzęt, a część cech (nazwa, id, status, logika statusu) jest wspólna,
  a część (RAM/rdzenie, lumeny/rozdzielczość, megapiksele/4K) specyficzna.
  Wspólna logika statusu siedzi w bazie, dane specyficzne w podklasach.
- `User` (abstrakcyjna) → `Student`, `Employee` — analogicznie. **Warto zauważyć,
  że limit wypożyczeń NIE jest w podklasach** (np. nie ma `Student.MaxRentals`).
  Gdyby tak było, zmiana limitu wymagałaby edycji dwóch klas — dlatego limit jest
  w `RentalLimits`, a podklasy różnią się tylko danymi domenowymi (indeks / wydział).
- Nie tworzyłem hierarchii „dla obiektowości". Tam, gdzie wystarczyłby osobny
  typ bez wspólnego zachowania, nie dziedziczyłem.

### 5. Jawna obsługa niepowodzeń

Operacje, które mogą się nie powieść z powodu reguły biznesowej, nie zwracają
cichych `false`, lecz **rzucają wyjątki domenowe**:

- `EquipmentNotAvailableException` — sprzęt niedostępny / już wypożyczony,
- `RentalLimitExceededException` — przekroczony limit aktywnych wypożyczeń,
- `EntityNotFoundException` — brak podmiotu o podanym id,
- `DomainException` — wspólna podstawa.

Serwis rzuca, **UI łapie** i pokazuje czytelną wiadomość (`[BLOKOWANO] ...`).
To jawnie pokazuje, *kiedy* i *dlaczego* operacja była zablokowana (widać to w
kroku 4 scenariusza demo).

### 6. Co jest opcją „dla chętnych" i dlaczego

Zaimplementowałem wszystkie trzy opcje, bo wzmacniają strukturę:
- **pełne menu tekstowe** (`InteractiveMenu`) — pokazuje, że warstwa UI jest
  pełnoprawna, a nie tylko skrypt demo;
- **zapis/odczyt JSON** (`JsonStateStore`) — pokazuje warstwę trwałości osobno
  od logiki;
- **filtry raportów** (pełny raport / tylko dostępny / tylko przeterminowane) w
  pozycji 10 menu.

---

## Gdzie w projekcie widać kohezję, coupling i odpowiedzialności

| Aspekt | Gdzie widać |
|---|---|
| **Kohezja** (jedna odpowiedzialność) | `LateFeePolicy` tylko liczy karę; `RentalLimits` tylko podaje limity; `ReportService` tylko czyta; `Stores` tylko przechowują; `Equipment`/`Rental` pilnują własnych niezmienników |
| **Niskie coupling** | Serwisy zależą od interfejsów (`I*Store`, `IClock`), nie od konkretnych klas; `Domain` ma zerowe zależności; `ReportService` nie zna `RentalService`; trwałość przez DTO, nie przez graf obiektów |
| **Podział odpowiedzialności** | `Program.cs` (argumenty) / `WypozyczalniaApp` (kompozycja) / `Services` (logika) / `Stores` (przechowywanie) / `Factories` (id + tworzenie) / `Ui` (wejście/wyjście) |
| **Jawne niepowodzenia** | Wyjątki domenowe rzucane w `RentalService`, łapane w `Ui` |
| **Dziedziczenie z modelu** | `Equipment→{Laptop,Projector,Camera}`, `User→{Student,Employee}` — tylko *is-a*, bez „dziedziczenia dla kodu" |

---

## Założenia i ograniczenia

- Stan trzymany **w pamięci** (in-memory stores); trwałość opcjonalnie w JSON.
  Interfejsy `I*Store` pozwalają podmienić je na bazę danych bez zmiany serwisów.
- W scenariuszu demo upływ czasu jest **symulowany** (`FakeClock`), aby
  deterministycznie pokazać zwrot w terminie i po terminie.
- Kwoty i limity są parametrami domyślnymi w `BusinessRules` — łatwo je zmienić
  pod własną wypożyczalnię.
