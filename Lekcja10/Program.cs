namespace Lekcja10;
class Program
{
    static void Main(string[] args)
    {
        //#ToDo: Zadanie rozgrzewkowe: Stwórz program, który za pomocą pętli wyświetli 7 kolejnych potęg liczby 2
        //2, 4, 8, 16...
        //znamy liczbę iteracji -> for(odkąd, dokąd, co po każdym wykonaniu)

        int wynik = 1; //jedna wartość

        for(int i = 0; i < 7; i++) // i = 0..6 -> 7 obrotów
        {
            // wynik = wynik*2;
            wynik *= 2; // skrót od wynik = wynik * 2
            Console.Write(wynik + " "); // Write - bez przejścia do nowej linii
        }

       int result = 1; //jedna wartość
       int[] wyniki = {1,2,3};  //wiele wartości
       Console.WriteLine(wyniki[0]); // indeksy od 0 -> pierwszy element (1)
       Console.WriteLine(wyniki[1]); // drugi element (2)


        //#ToDo: Zadanie 1: Korzystając z poznanych informacji o tablicach spróbuj stworzyć tablicę napisów,
        // która będzie zawierała twoje ulubione gry, filmy lub postaci.

        string[] favoriteGames = { // rozmiar (5) wynika z liczby elementów
            "Minecraft",
            "The Witcher 3",
            "Cyberpunk 2077",
            "Elden Ring",
            "Hollow Knight"
        };

        Console.WriteLine("Moje ulubione gry:" + favoriteGames[0] + ", " + favoriteGames[1] + ", " + favoriteGames[2] + ", " + favoriteGames[3] + ", " + favoriteGames[4]); // ręcznie, element po elemencie

        //dynamiczne tworzenie tablic
        string[] napisy = new string[5]; // 5 elementów, każdy = null
        int[] liczby = new int[10];      // 10 elementów, każdy = 0

        Console.WriteLine("Wartość domyślna dla inta: " + liczby[0]);    // 0
        Console.WriteLine("Wartość domyślna dla stringa: " + napisy[0]); // null -> pusty tekst

        Console.WriteLine(liczby[9]); // ostatni indeks = Length - 1
        //Console.WriteLine(liczby[10]); //Unhandled exception. System.IndexOutOfRangeException: Index was outside the bounds of the array.

        Console.WriteLine("Podaj rozmiar tablicy: ");
        int rozmiar = int.Parse(Console.ReadLine() ?? string.Empty); // ?? - gdy null, weź ""; tekst -> int
        int[] nums = new int[rozmiar]; // rozmiar znany dopiero w trakcie działania programu

        // string[] favoriteGames = {
        //     "Minecraft",
        //     "The Witcher 3",
        //     "Cyberpunk 2077",
        //     "Elden Ring",
        //     "Hollow Knight"
        // };

        // wyświetlanie pętlą for:
        for (int i = 0; i < favoriteGames.Length; i++) // Length - liczba elementów tablicy
        {
            string item = favoriteGames[i];
            Console.WriteLine($"game:{item}"); // $"..." - interpolacja, {item} wstawia wartość
        }

        //#ToDo: Zadanie 2: Wróć do zadania rozgrzewkowego (z potęgami). Spróbuj umieścić wyniki w tablicy.

        int wynik2 = 1; //jedna wartość
        int[] numbers = new int[7]; // miejsce na 7 wyników

        for(int i = 0; i < numbers.Length; i++)
        {
            wynik2 *= 2;
            numbers[i] = wynik2; // zapis wyniku pod indeksem i
            Console.Write(wynik2 + " ");
        }

        Console.WriteLine(numbers[2].GetType()); // typ elementu -> System.Int32 (czyli int)


    }
}