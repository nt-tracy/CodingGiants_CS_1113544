# 🧠 Ściąga C# — wszystko, co już umiemy

---

## 0. Szkielet programu i uruchamianie

```csharp
namespace Lekcja11;

class Program
{
    static void Main(string[] args)   // tu startuje program
    {
        // twój kod
    }
}
```

| Co chcę zrobić | Komenda w terminalu |
|---|---|
| nowy projekt | `dotnet new console -n LekcjaX --use-program-main` |
| wejść do folderu | `cd LekcjaX` |
| uruchomić | `dotnet run` |
| zatrzymać zawieszony program | `Ctrl + C` |

Komentarze: `// jedna linia` oraz `/* wiele linii */`

---

## 1. Konsola - wypisywanie i wczytywanie

```csharp
Console.WriteLine("Tekst");   // wypisz + nowa linia
Console.Write("Tekst");       // wypisz BEZ nowej linii
Console.Clear();              // wyczyść ekran
Console.ReadKey();            // czekaj na dowolny klawisz

string imie = Console.ReadLine() ?? string.Empty;   // wczytaj tekst
char znak = Console.ReadKey().KeyChar;               // wczytaj JEDEN znak
```

**3 sposoby łączenia tekstu ze zmiennymi:**

```csharp
Console.WriteLine("Mam " + wiek + " lat");          // konkatenacja +
Console.WriteLine($"Mam {wiek} lat");               // interpolacja $ i { }
Console.WriteLine("Mam {0} lat, {1}", wiek, imie);  // indeksowanie {0}, {1}
```

---

## 2. Zmienne i typy

`typ nazwaZmiennej = wartość;`

| Typ | Co trzyma | Przykład |
|---|---|---|
| `string` | tekst | `"Adam"` |
| `char` | jeden znak | `'K'` |
| `int` | liczba całkowita | `14` |
| `long` | DUŻA liczba całkowita | `98010112345` |
| `float` | z przecinkiem (mało dokładny) | `60.9f` ← literka **f**! |
| `double` | z przecinkiem (dokładniejszy) | `3.14` |
| `decimal` | z przecinkiem (najdokładniejszy, do pieniędzy) | `19.99m` ← literka **m**! |
| `bool` | prawda / fałsz | `true`, `false` |

### Parsowanie — zamiana tekstu z klawiatury na liczbę

```csharp
int wiek = int.Parse(Console.ReadLine() ?? string.Empty);
double x = double.Parse(Console.ReadLine() ?? string.Empty);
```

⚠️ Na polskim Windowsie liczby z przecinkiem wpisujemy **z przecinkiem**: `3,5` (nie `3.5`).

### float vs double vs decimal

Komputer zapisuje `float` i `double` w systemie dwójkowym, więc niektóre ułamki (np. 0,1) są tylko **przybliżone**:

```csharp
Console.WriteLine(0.1 + 0.2);      // double  → 0,30000000000000004 😱
Console.WriteLine(0.1m + 0.2m);    // decimal → 0,3 ✅
```

Podpowiedź: spróbuj też dodać `0.1` **dziesięć razy w pętli** dla każdego typu i porównaj z `1`.

---

## 3. Matematyka

```csharp
+  -  *  /     // dodawanie, odejmowanie, mnożenie, dzielenie
%              // MODULO - reszta z dzielenia: 21 % 8 → 5,  x % 2 == 0 → liczba parzysta
x += 5;        // to samo co x = x + 5   (działa też -=, *=, /=)
i++;  i--;     // +1 / -1
```

⚠️ **Pułapka dzielenia:** `int / int` daje wynik **całkowity**!

```csharp
Console.WriteLine(5 / 2);          // 2   😱
Console.WriteLine((float)5 / 2);   // 2,5 ✅ (rzutowanie)
Console.WriteLine(5 / 2.0);        // 2,5 ✅
```

⚠️ **Dzielenie przez zero:** dla `int` program się wysypie (`DivideByZeroException`), dla `double` dostaniesz `∞` albo `NaN`. Zabezpiecz się `if`-em **zanim** podzielisz.

### Biblioteka `Math`

| Zapis | Co robi |
|---|---|
| `Math.Pow(2, 3)` | potęga 2³ = 8 |
| `Math.Sqrt(16)` | pierwiastek = 4 |
| `Math.Max(a, b)` / `Math.Min(a, b)` | większa / mniejsza z dwóch |
| `Math.Round(x, 2)` | zaokrąglenie do 2 miejsc po przecinku |
| `Math.Abs(-5)` | wartość bezwzględna = 5 |
| `Math.Ceiling(2.1)` | zaokrąglenie w górę = 3 |
| `Math.PI` | liczba π |
| `Math.Log(x)` | logarytm naturalny |

⚠️ `Math.Sqrt` z liczby ujemnej daje `NaN` (Not a Number) → sprawdź `if (x >= 0)`.

Wzory na pola: kwadrat `a*a`, prostokąt `a*b`, trójkąt `a*h/2`, koło `Math.PI * r*r`.

---

## 4. Logika — `bool` i operatory

| Operator | Znaczenie | | Operator | Znaczenie |
|---|---|---|---|---|
| `==` | równe | | `&&` | I (oba muszą być true) |
| `!=` | różne | | `\|\|` | LUB (wystarczy jedno true) |
| `>` `<` | większe / mniejsze | | `!` | NIE (odwraca) |
| `>=` `<=` | większe lub równe / mniejsze lub równe | | | |

```csharp
bool pelnoletni = wiek >= 18;
bool moze = (wiek >= 13 && pieniadze >= 21);     // oba warunki
bool wejdzie = (wiek >= 16 || zOpiekunem);       // wystarczy jeden
```

⚠️ `=` to **przypisanie**, `==` to **porównanie**.

**Operator trójargumentowy** — krótkie „jeśli tak, to…, w przeciwnym razie…”:

```csharp
string tekst = czyPelnoletni ? "Tak" : "Nie";
```

---

## 5. Instrukcje warunkowe

```csharp
if (temp < 0)
{
    Console.WriteLine("Mróz!");
}
else if (temp < 15)
{
    Console.WriteLine("Chłodno");
}
else
{
    Console.WriteLine("Ciepło");
}
```

💡 Przy `else if` **kolejność ma znaczenie** — program wchodzi do **pierwszego** spełnionego warunku i resztę pomija.

### `switch` — gdy sprawdzamy jedną zmienną na wiele sposobów 👉 zad. 9

```csharp
switch (wybor)
{
    case "1":
        Console.WriteLine("Start gry");
        break;
    case "2":
    case "opcje":                     // dwa przypadki → ten sam kod
        Console.WriteLine("Opcje");
        break;
    default:                          // gdy nic nie pasuje
        Console.WriteLine("Nie ma takiej opcji");
        break;
}
```

---

## 6. Napisy (`string`) 

```csharp
string zdanie = "Ala ma Kota";
zdanie.Length               // liczba znaków → 11
zdanie.ToLower()            // "ala ma kota"   (ToUpper() → wielkie)
zdanie.Contains("ma")       // true
zdanie[0]                   // pierwszy znak → 'A'  (jak w tablicy!)
liczba.ToString()           // liczba → tekst
```

💡 `Contains` rozróżnia wielkość liter! `"Kot".Contains("kot")` → `false`. Najpierw zrób `ToLower()` 😉

💡 Do napisu można doklejać znaki w pętli: `haslo += 'a';`

---

## 7. Losowanie

```csharp
Random r = new Random();       // raz, na początku programu
int a = r.Next(100);           // 0 … 99
int b = r.Next(1, 7);          // 1 … 6   ⚠️ górna granica NIE jest wliczana!
```

Losowy element z tablicy / losowy znak z napisu:

```csharp
string[] teksty = { "Powodzenia", "Do boju", "Dasz radę" };
string losowy = teksty[r.Next(teksty.Length)];

string znaki = "abcdefgh123";
char losowyZnak = znaki[r.Next(znaki.Length)];
```

---

## 8. Pętle

### `for` — gdy **wiemy**, ile razy

```csharp
for (int i = 0; i < 10; i++)       // start; warunek; krok
{
    Console.WriteLine(i);          // 0 … 9
}
// i += 2  → co dwa,   i--  → odliczanie w dół
```

### `while` — gdy **nie wiemy**, ile razy (powtarzaj, dopóki warunek jest spełniony)

```csharp
while (haslo != podane)
{
    Console.WriteLine("Złe hasło, spróbuj ponownie");
    podane = Console.ReadLine() ?? string.Empty;   // bez tego pętla nigdy się nie skończy!
}
```

### `break` i `continue`

```csharp
break;      // natychmiast KOŃCZY pętlę
continue;   // pomija resztę TEGO obrotu i idzie do następnego
```

⚠️ **Pułapka menu:** `break` wewnątrz `switch` wychodzi **tylko ze switcha**, a nie z pętli! Dlatego do wyjścia z menu użyj zmiennej-flagi:

```csharp
bool dziala = true;
while (dziala)
{
    // ... wypisz menu, wczytaj wybór ...
    switch (wybor)
    {
        // ...
        case "0":
            dziala = false;   // przy następnym sprawdzeniu warunku pętla się skończy
            break;
    }
}
```

💡 **Licznik** (np. prób, kliknięć „Graj”): `int licznik = 0;` **przed** pętlą, `licznik++;` w środku.

---

## 9. Tablice

```csharp
int[] oceny = { 5, 4, 6 };            // od razu z wartościami
double[] wyniki = new double[5];      // 5 miejsc, każde = 0

oceny[0]          // PIERWSZY element (indeksy od 0!)
oceny.Length      // liczba elementów → 3
oceny[oceny.Length - 1]   // ostatni element
```

Wypełnianie i przeglądanie tablicy pętlą:

```csharp
for (int i = 0; i < wyniki.Length; i++)
{
    Console.Write($"Podaj liczbę nr {i + 1}: ");
    wyniki[i] = double.Parse(Console.ReadLine() ?? string.Empty);
}
```

⚠️ `tab[tab.Length]` → `IndexOutOfRangeException` (wyszedłeś poza tablicę). Warunek w pętli to `i < Length`, **nie** `i <= Length`.

---

## 10. `enum`

`enum` definiujemy **poza** `Main` (np. nad `class Program`):

```csharp
namespace LekcjaX;

enum Kolor { Czerwony, Zielony, Niebieski }   // Czerwony = 0, Zielony = 1, Niebieski = 2

class Program
{
    static void Main(string[] args)
    {
        Kolor k = Kolor.Zielony;
        Console.WriteLine(k);            // Zielony
        Console.WriteLine((int)k);       // 1      ← rzutowanie enum → int

        int nr = 2;
        Kolor wybrany = (Kolor)nr;       // Niebieski ← rzutowanie int → enum
    }
}
```

Sprawdzenie, czy taka wartość istnieje w enumie:

```csharp
bool istnieje = Enum.IsDefined(typeof(Kolor), nr);   // true / false
```

💡 Wypisanie wszystkich opcji: pętla `for` po liczbach + rzutowanie `(Kolor)i`.

---

## 11. Błędy i debugowanie

**Okno Problems / Error List** pokazuje błędy **przed** uruchomieniem (czerwone podkreślenia). Czytaj numer linii i opis!

| Najczęstszy błąd | Przykład |
|---|---|
| brak średnika `;` | `int a = 5` |
| zła wielkość liter | `Console.writeline` zamiast `Console.WriteLine` |
| niezamknięte nawiasy / cudzysłów | `{ ... )`, `"tekst` |
| zły typ | `int wiek = "12";` |
| `=` zamiast `==` | `if (a = 5)` |
| dzielenie całkowite | `int / int` → ucięty wynik |
| wyjście poza tablicę | `i <= tab.Length` |
| dzielenie przez 0 | brak `if` przed dzieleniem |
| nieskończona pętla | warunek `while` nigdy nie robi się `false` |

**Debugowanie krok po kroku (VS Code / Visual Studio):**

1. Kliknij na lewo od numeru linii → pojawi się czerwona kropka (**breakpoint**) albo `F9`.
2. Uruchom z debugerem: `F5`.
3. Program zatrzyma się na kropce — najedź myszką na zmienną, żeby zobaczyć jej wartość (albo patrz w panel *Variables*).
4. `F10` — następna linia, `F11` — wejdź do środka metody, `F5` — leć dalej.

💡 Zawsze pytaj: **„co POWINNO być w tej zmiennej, a co JEST?”** — tam, gdzie się różni, siedzi błąd.

💡 **AI jako pomocnik:** wklej komunikat błędu i fragment kodu, poproś o **wyjaśnienie**, nie o gotowca. Potem sprawdź, czy rozumiesz poprawkę.

---

## 🗺️ Szybka mapa: zadanie → sekcja ściągi

| Zadanie | Zajrzyj do |
|---|---|
| 1. Hello Console | 1, 2, 6 (`Length`) |
| 2. Kalkulator | 2 (parsowanie), 3 (dzielenie przez 0), 5 |
| 3. Paintball 16+ | 4 (`&&`, `\|\|`) |
| 4. Czujnik temperatury | 5 (`else if`) |
| 5. Generator hasła | 6, 7, 8 (`for`) |
| 6. Zgadnij liczbę | 7, 8 (`while`, licznik, `break`) |
| 7. Detektor słów | 6 (`ToLower`, `Contains`), 4 |
| 8. GitHub | 12 |
| 9. Menu gry | 5 (`switch`), 8 (flaga!), 7 (losowy tekst) |
| 10. Tryby gry | 10 (`enum`), 5 |
| 11. Precyzja | 2 (float/double/decimal), 3 (`Math.Round`) |
| 12. Kalkulator naukowy | 3 (`Math`), 5 |
| 13. Dziennik ocen | 9 (tablice + schematy), 3 (`/` i średnia) |
| 14. Debugowanie | 11 |

**Powodzenia! 🚀**