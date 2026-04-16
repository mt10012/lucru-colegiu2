using System;

class Calcul
{
    int n1;
    int n2;
    public Calcul(int n1, int n2)
    {
        this.n1 = n1;
        this.n2 = n2;
    }
    public int SecOre()
    {
        if (n1 == 0)
            return 0;

        return n1*3600;
    }
    public int SecMin()
    {
        if (n2 == 0)
            return 0;

        return n2 * 60;
    }
    Calcul() { }
}
class Program
{
    static void Main()
    {
        int n1;
        int n2;
        Console.Write("Introdu numarul de ore: ");
        n1 = int.Parse(Console.ReadLine());
        Console.Write("Introdu numarul de minute: ");
        n2 = int.Parse(Console.ReadLine());

        Calcul c = new Calcul(n1, n2);
        Console.Write("Ore -> Secunde: ");
        Console.WriteLine(c.SecOre());
        Console.Write("Minute -> Secunde: ");
        Console.WriteLine(c.SecMin());
        Console.WriteLine("Apasati enter pt a iesi :)");
        Console.ReadKey();
    }
}