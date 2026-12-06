using System;
class Program
{
    static void Main(string[] args)
    {
        int[] zlotoWTurach = { 34, 12, 78, 5, 91, 23, 45, 67, 10, 56 };
        string tekst = "Raport z Zadania 1:";
        WypiszNaglowek(tekst);
        WypiszDane(zlotoWTurach);
    }

    static void WypiszNaglowek(string tekst)
    {
        Console.WriteLine(tekst);
    }

    static void WypiszDane(int[] dane)
    {
        foreach (int item in dane)
        {
            Console.Write(item+" ");
        }
    }
}