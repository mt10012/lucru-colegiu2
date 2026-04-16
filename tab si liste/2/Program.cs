using System;
using System.Collections.Generic;

class Produs
{
    public int Cod;
    public string Denumire;
    public double Pret;

    public void Citire()
    {
        Console.Write("Cod: ");
        Cod = Convert.ToInt32(Console.ReadLine());
        Console.Write("Denumire: ");
        Denumire = Console.ReadLine();
        Console.Write("Pret: ");
        Pret = Convert.ToDouble(Console.ReadLine());
    }

    public void Afisare()
    {
        Console.WriteLine(Cod + " - " + Denumire + " - " + Pret + " lei");
    }
}

class Program
{
    static void Main()
    {
        List<Produs> lista = new List<Produs>();

        Console.Write("Numar produse: ");
        int n = Convert.ToInt32(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Produs p = new Produs();
            p.Citire();
            lista.Add(p);
        }

        Console.WriteLine("\nProduse cu pret > 100:");

        foreach (Produs p in lista)
        {
            if (p.Pret > 100)
                p.Afisare();
        }

        Console.Write("\nIntrodu codul produsului de eliminat: ");
        int cod = Convert.ToInt32(Console.ReadLine());

        lista.RemoveAll(p => p.Cod == cod);

        Console.WriteLine("\nLista dupa eliminare:");

        foreach (Produs p in lista)
        {
            p.Afisare();
        }
    }
}
