using System;
using System.IO;

class Carte
{
    public string Titlu;
    public string Autor;
    public double Pret;
}

class Program
{
    static bool EsteVocala(char c)
    {
        c = char.ToLower(c);
        return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u';
    }

    static void Main()
    {
        Carte[] carti = new Carte[5];

        for (int i = 0; i < 5; i++)
        {
            carti[i] = new Carte();
            Console.WriteLine("titlul:");
            carti[i].Titlu = Console.ReadLine();
            Console.WriteLine("autorul:");
            carti[i].Autor = Console.ReadLine();
            Console.WriteLine("pretul:");
            carti[i].Pret = double.Parse(Console.ReadLine());
        }

        Console.WriteLine("Carti cu pret mai mare de 100:");
        for (int i = 0; i < 5; i++)
        {
            if (carti[i].Pret > 100)
                Console.WriteLine(carti[i].Titlu + " - " + carti[i].Autor + " - " + carti[i].Pret);
        }

        string[] linii = File.ReadAllLines("carti.txt");
        using (StreamWriter sw = new StreamWriter("titlu.txt"))
        {
            foreach (string linie in linii)
            {
                string[] p = linie.Split(',');
                string titlu = p[0];
                if (titlu.Length > 0 && EsteVocala(titlu[0]))
                    sw.WriteLine(linie);
            }
        }
    }
}
