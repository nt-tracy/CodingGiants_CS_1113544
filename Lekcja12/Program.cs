using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Lekcja12;

class Program
{
    static void Main(string[] args)
    {
        // JapaneseCalendar japaneseCalendar = new JapaneseCalendar();

        // Zadanie 1 - Bohater gry:
        // Stwórz prosty program, w którym wykorzystując zmienne zdefiniujesz podstawowe informacje o bohaterze gry RPG,
        // a następnie wypiszesz je na ekranie w formie spójnego komunikatu.
        // Zdefiniuj: nick, maksymalny i aktualny pasek życia siłę, zręczność i inteligencję.

        // * Dodatkowe: Dodaj więcej cech bohatera gry.
        // * Dodatkowe: Niech pasek życia wyświetla się jako procent.

        string nick = "Tracy";       // nazwa bohatera

        int maxHp = 100;             // maksymalne życie
        int currentHp = 75;          // aktualne życie

        int strength = 15;           // siła
        int agility = 10;            // zręczność
        int intelligence = 12;       // inteligencja

        Console.WriteLine("===Karta postaci===");
        Console.WriteLine($"Nick: {nick}");                 // $"..." - interpolacja, {zmienna} wstawia wartość
        Console.WriteLine($"HP: {currentHp}/{maxHp}");
        Console.WriteLine($"Siła: {strength}");
        Console.WriteLine($"Zręczność: {agility}");
        Console.WriteLine($"Inteligencja: {intelligence}");



        // Zadanie 2 - Bohaterowie gry:
        // Zmodyfikuj stworzony wcześniej program, aby wykorzystywał metodę do tworzenia bohatera,
        // a następnie stwórz dwóch nowych bohaterów.


        // Zadanie 3 - Bohaterowie gry i ich moc magiczna:
        // Zmodyfikuj stworzony wcześniej program dodając bohaterom manę.
        // Wynik procentowy hp i many obliczaj metodą.


        // Zadanie 4 - Atakowanie wroga:
        // Napisz prosty symulator atakowania wroga z wykorzystaniem różnych ataków.
        // Stwórz przynajmniej 3 typy ataków.


        // CharacterInfo();   // błąd! metoda wymaga 3 argumentów: nick, currentHp, maxHp
        // CharacterInfo();

        // Metody, których używaliśmy już wcześniej - też mają nazwę, argumenty w ( ) i zwracają wynik:
        // Math.Abs(-3);                       // argument: -3        -> zwraca 3
        // Math.Pow(3,5);                      // argumenty: 3 i 5    -> zwraca 243
        // Math.Sqrt(4);                       // argument: 4         -> zwraca 2
        // "jakiś TEKST".Contains("iś");       // zwraca bool (true)
        // "jakiś TEKST".ToLower();            // zwraca string ("jakiś tekst")


        // Wywołanie metody void - po prostu wykonuje kod w środku, nic nie zwraca
        CharacterInfo("Tracy", 30, 60);

        // Wywołanie metody, która ZWRACA wynik - zapisujemy go do zmiennej
        double percent = GetPercent(30, 60);
        Console.WriteLine(percent);   // 50

        // Przeciążanie metod - ta sama nazwa, różne argumenty.
        // Program sam wybiera wersję po tym, co podamy w ( ):
        Attack();                     // wersja bez argumentów
        Attack("Tracy");              // wersja z jednym stringiem
        Attack("Goblin", 20);         // wersja ze stringiem i intem
    }

    // void = metoda NIC nie zwraca (tylko coś robi, np. wypisuje)
    // w ( ) są parametry - dane, które przekazujemy do metody
    static void CharacterInfo(string nick, int currentHp, int maxHp)
    {
        Console.WriteLine("Jestem superbohaterem");
        Console.WriteLine($"Nazywam się: {nick}");

        double hpPercent = (double) currentHp / maxHp * 100;   // (double) - żeby nie było dzielenia całkowitego!
        Console.WriteLine($"Mam {hpPercent}% życia");

    }

    static void kiepskiOpis(string nazwa )
    {


    }

    // double = metoda ZWRACA liczbę typu double
    static double GetPercent(int current, int max)
    {
        double percent = (double) current / max * 100;
        return percent;   // return - oddaje wynik tam, skąd metodę wywołano

    }

    // [Modyfikatory] Typ Nazwa (Lista argumentów)
    // {
    //     [Ciało metody]
    //     return dane w zwracanym typie
    // }

    //przeciążanie metod - kilka metod o tej samej nazwie, ale z różnymi parametrami
    static void Attack()
    {
        //atak podstawowy
        Console.WriteLine("Atak podstawowy!");
    }

    static void Attack(string nick)
    {
        //atak wykonany przez gracza XYZ
        Console.WriteLine($"{nick} atakuje!");
    }

    static void Attack(string enemy, int damage)
    {
        Console.WriteLine($"Zadales graczowi {enemy} {damage} damage!");
    }

}