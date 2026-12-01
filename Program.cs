


Console.WriteLine("salon samodochodowy");
Console.WriteLine("wybierz akcje: ");
Console.WriteLine("1. wyswietl wszystkie auta");
Console.WriteLine("2. dodaj auto");
Console.WriteLine("3. prowadz");
Console.WriteLine("4. zatrzymaj");
Console.WriteLine("5. opisz auto");
Console.WriteLine("6. promocja");

List<Auto> auta = new List<Auto>();

if (int.TryParse(Console.ReadLine(), out int wybor))
{
    if (wybor == 1)
    {
        Console.WriteLine("wyswietlanie wszystkich aut");

        foreach (Auto auto in auta)
        {
            auto.Opisz();
        }
    }
    else if (wybor == 2)
    {
        Console.WriteLine("dodawanie aut");

        Console.WriteLine("podaj marke:");
        string marka = Console.ReadLine();

        Console.WriteLine("podaj model:");
        string model = Console.ReadLine();

        Console.WriteLine("podaj cene:");
        if (decimal.TryParse(Console.ReadLine(), out decimal cena))
        {
            Console.WriteLine("podaj przebieg:");
            if (int.TryParse(Console.ReadLine(), out int przebieg))
            {
                Console.WriteLine("podaj rocznik:");
                if (int.TryParse(Console.ReadLine(), out int rocznik))
                {
                    auta.Add(new Auto(cena, model, marka, przebieg, rocznik));
                    Console.WriteLine("dodano auto");
                }
            }
        }
    }
    else if (wybor == 3)
    {
        if (auta.Count > 0)
            auta[0].Prowadz();
        else
            Console.WriteLine("brak aut w salonie");
    }
    else if (wybor == 4)
    {
        if (auta.Count > 0)
            auta[0].Zatrzymaj();
        else
            Console.WriteLine("brak aut w salonie");
    }
    else if (wybor == 5)
    {
        if (auta.Count > 0)
            auta[0].Opisz();
        else
            Console.WriteLine("brak aut w salonie");
    }
    else if (wybor == 6)
    {
        if (auta.Count > 0)
            auta[0].Promocja();
        else
            Console.WriteLine("brak aut w salonie");
    }
    else
    {
        Console.WriteLine("nieprawidlowa opcja");
    }
}
else
{
    Console.WriteLine("wpisz poprawna liczbe");
}
﻿
