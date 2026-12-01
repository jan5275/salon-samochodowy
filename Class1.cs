
class Auto
{
    public decimal Cena { get; set; }
    public string Model { get; set; }
    public string Marka { get; set; }
    public int Przebieg { get; set; }
    public int Rocznik { get; set; }

    public Auto(decimal cena, string model, string marka, int przebieg, int rocznik)
    {
        Cena = cena;
        Model = model;
        Marka = marka;
        Przebieg = przebieg;
        Rocznik = rocznik;
    }

    public void Prowadz()
    {
        Console.WriteLine("prowadzisz auto");
    }

    public void Zatrzymaj()
    {
        Console.WriteLine("zatrzymales auto");
    }

    public void Opisz()
    {
        Console.WriteLine("marka: " + Marka);
        Console.WriteLine("model: " + Model);
        Console.WriteLine("cena: " + Cena);
        Console.WriteLine("przebieg: " + Przebieg);
        Console.WriteLine("rocznik: " + Rocznik);
    }

    public void Promocja()
    {
        Cena = Cena * 0.9m;
        Console.WriteLine("nowa cena: " + Cena);
    }
}
