namespace Lekcja13;
using System.Collections.Generic;   // tu "mieszka" List<> (w nowych projektach dodane automatycznie)

class Program
{
    static void Main(string[] args)
    {
        // #0 ToDo: Spis dropów w grze:
        // Stwórz 5-cio elementową tablicę przechowującą informację o przedmiotach możliwych do zdobycia w grze.
        // Wypisz te elementy na ekran. (skorzystaj z pętli for do wypisania wszystkich elementów)

        string item = "Miecz";                                  //ZMIENNA - jedna wartość
        string[] itemy = {"Miecz", "Tarcza", "Zbroja"};         //TABLICA - wiele wartości, stały rozmiar

        // wypisanie tablicy pętlą for - i to indeks (od 0 do Length - 1)
        for (int i = 0; i < itemy.Length; i++)
        {
            Console.WriteLine(itemy[i]);
        }


        // #1 - Wprowadzenie do list

        List<string> strings = new List<string>();   // nowa, PUSTA lista tekstów
        strings.Add("slowo1");                       // Add - dodaje element na koniec listy
        strings.Add("slowo2");

        Console.WriteLine(strings[0]);               // indeksy jak w tablicy - od 0 -> "slowo1"

        //lista pusta
        // List<typ> nazwa = new List<typ>()

        //lista z elementami
        // List<typ> nazwa = new(){element1, element2, element3}


        // #2 ToDo: Dodanie przedmiotu do ekwipunku:
        // Stwórz metodę, która doda do listy z ekwipunkiem wybrany przedmiot z tablicy.
        // Sprawdź na początku czy podany indeks jest poprawny i nie wychodzi poza zakres
        // Przykładowe użycie funkcji:

        string[] items = { "Mikstura życia", "Mikstura many", "Antidotum", "Zwój teleportu", "Bomba dymna" };  // co MOŻNA zdobyć
        List<string> inventory = new List<string>();                                                          // co gracz MA

        AddItem(inventory, items, 2);    // dodaje items[2] -> "Antidotum"

        Random rng = new Random();       // obiekt do losowania - tworzymy raz i przekazujemy do metody
        AddRandomItem(inventory, items, rng); // dodaje losowy przedmiot do ekwipunku


        // #3 Wprowadzenie foreach

        // for, while
        // foreach ( typ element in lista){}

        // foreach - bierze po kolei KAŻDY element listy, bez indeksu
        foreach (string element in strings)
        {
            Console.Write(element + ", ");
        }
        Console.WriteLine();             // nowa linia po wypisaniu listy


        // #4 ToDo - Wyświetlanie ekwipunku:
        // Stwórz metodę wypisującą zawartość przekazanej do niej listy wraz z nagłówkiem do wyświetlenia.
        // Następnie wykorzystaj ją wypisując zawartość ekwipunku.
        // Jeśli lista nie ma żadnych elementów, od razu wypisz taki komunikat

        PrintList("EKWIPUNEK GRACZA", inventory);


        // #5 ToDo - dokumentacja
        // Sprawdź na oficjalnej stronie z dokumentacją języka jak działają te metody i przetestuj ich przykładowe użycie.
        // - Count - zlicza elementy listy
        // - Contains - czy zawiera
        // - Remove - usunięcie
        // - RemoveAt

        // Przykłady na liście strings (na start: "slowo1", "slowo2"):
        Console.WriteLine(strings.Count);               // 2 - ile elementów (w tablicy: Length)
        Console.WriteLine(strings.Contains("slowo1"));  // True - czy jest taki element
        strings.Remove("slowo1");                       // usuwa element o podanej WARTOŚCI
        strings.RemoveAt(0);                            // usuwa element o podanym INDEKSIE (teraz to "slowo2")
        Console.WriteLine(strings.Count);               // 0 - lista jest już pusta


        // #ToDo (additional)
        // Zadanie 4 - Zarządzanie ekwipunkiem:  Stwórz system zarzadzania ekwipunkiem, który:
        // sprawdzi zapełnienie ekwipunku,
        // sprawdzi posiadanie wskazanego przedmiotu
        // usunie wskazany przedmiot z ekwipunku
        // usunie losowy przedmiot z ekwipunku

    }

    // Dodaje do ekwipunku przedmiot z tablicy items o podanym indeksie
    static void AddItem(List<string> inventory, string[] items, int index )
    {
        int lengthTab = items.Length;
        if ( index >= lengthTab || index < 0)       // poprawne indeksy: 0 ... Length - 1
        {
            Console.WriteLine("Nieprawidłowy indeks przedmiotu!");
            return;                                 // return w metodzie void - kończy ją od razu
        }

        string item = items[index];
        inventory.Add(item);                        // lista zmienia się też poza metodą!
        Console.WriteLine("Dodano do ekwipunku: " + item);

    }

    // Dodaje do ekwipunku losowy przedmiot z tablicy items
    static void AddRandomItem(List<string> inventory, string[] items, Random rng)
    {
        int index = rng.Next(items.Length);         // losuje 0 ... Length - 1 (górna granica niewliczana)
        AddItem(inventory, items, index);           // metoda może wywołać inną metodę
    }

    // Wypisuje nagłówek i wszystkie elementy listy (albo komunikat, gdy jest pusta)
    static void PrintList(string header, List<string> inventory)
    {
        Console.WriteLine($"\n====={header}=====");   // \n - nowa linia
        // foreach ( typ element in lista){}

        if (inventory.Count == 0)                   // Count - liczba elementów listy
        {
            Console.WriteLine("Brak elementów");
            return;                                 // pusta lista - nie ma czego wypisywać
        }

        foreach(string item in inventory)
        {
            Console.WriteLine("- " + item);

        }
    }

    static void MyMethod()
    {

    }

}