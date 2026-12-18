namespace Lekcja13;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // #0 ToDo: Spis dropów w grze:  
        // Stwórz 5-cio elementową tablicę przechowującą informację o przedmiotach możliwych do zdobycia w grze. 
        // Wypisz te elementy na ekran. (skorzystaj z pętli for do wypisania wszystkich elementów)


        
        
        
        // #1 - Wprowadzenie do list


        
        
        
        // #2 ToDo: Dodanie przedmiotu do ekwipunku:  
        // Stwórz metodę, która doda do listy z ekwipunkiem wybrany przedmiot z tablicy. 
        // Sprawdź na początku czy podany indeks jest poprawny i nie wychodzi poza zakres
        // Przykładowe użycie funkcji:

        string[] items = { "Mikstura życia", "Mikstura many", "Antidotum", "Zwój teleportu", "Bomba dymna" };
        List<string> inventory = new List<string>();

        // AddItem(inventory, items, 2); //#ToDo

        Random rng = new Random();
        // AddRandomItem(inventory, items, rng); //#ToDo: additional - dodaj losowy element do listy z ekwipunkiem



        // #3 Wprowadzenie foreach


        
        
        
        
        // #4 ToDo - Wyświetlanie ekwipunku:  
        // Stwórz metodę wypisującą zawartość przekazanej do niej listy wraz z nagłówkiem do wyświetlenia. 
        // Następnie wykorzystaj ją wypisując zawartość ekwipunku. 
        // Jeśli lista nie ma żadnych elementów, od razu wypisz taki komunikat 

        // PrintList("EKWIPUNEK GRACZA", inventory); #ToDo


        // #5 ToDo - dokumentacja
        // Sprawdź na oficjalnej stronie z dokumentacją języka jak działają te metody i przetestuj ich przykładowe użycie. 
        // - Count 
        // - Contains 
        // - Remove 
        // - RemoveAt


        // #ToDo (additional)
        // Zadanie 4 - Zarządzanie ekwipunkiem:  Stwórz system zarzadzania ekwipunkiem, który: 
        // sprawdzi zapełnienie ekwipunku, 
        // sprawdzi posiadanie wskazanego przedmiotu 
        // usunie wskazany przedmiot z ekwipunku
        // usunie losowy przedmiot z ekwipunku

    }
}
