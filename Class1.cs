using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal class Auto
    {
        public double Cena { get; set; }
        public string Marka  { get; set; }
        public int Przebieg { get; set; }
        public int Rocznik { get; set; }
        public bool CzyJedzie {  get; set; }
    }
}
public void Prowadz()
{
    if(CzyJedzie)
    {
        Przebieg = Przebieg + 100
        Console.WriteLine("przejechales 100 km!");
        Console.WriteLine("aktualny przebieg to" + Przebieg);
    }
}
