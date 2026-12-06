using System;
using System.Diagnostics.CodeAnalysis;
class Program
{
    static void Main(string[] args)
    {
        int[] zlotoWTurach = { 34, 12, 78, 5, 91, 23, 45, 67, 10, 56 };
        string tekst = "Raport z Zadania 1:";
        WypiszNaglowek(tekst);
        WypiszDane(zlotoWTurach);

        Console.WriteLine("\nSuma: "+ObliczSume(zlotoWTurach));
        Console.WriteLine("Średnia: "+ObliczSrednia(zlotoWTurach));
        Console.WriteLine("Maksimum: "+ZnajdzMaksimum(zlotoWTurach));
        
        int[,] mapa =
        {
            {5, 0, 12, 3},
            {8, 15, 2, 0},
            {4, 7, 20, 6}
        };

        string mapaTekst = "Mapa ("+mapa.GetLength(0)+" x "+mapa.GetLength(1)+")";
        WypiszNaglowek(mapaTekst);
        WypiszDane(mapa);

        Console.WriteLine("Przed sortowaniem: ");
        WypiszDane(KopiujTablice(zlotoWTurach));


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

    static void WypiszDane(int[,] dane)
    {
        for (int i = 0; i < dane.GetLength(0); i++)
        {
            for (int k = 0; k < dane.GetLength(1); k++)
            {
                Console.Write(dane[i, k]+" ");
            }
            Console.WriteLine();
        }
    }

    static int ObliczSume(int[] dane)
    {
        int suma=0;
        foreach (int item in dane)
        {
            suma+=item;
        }
        return suma;
    }

    static double ObliczSrednia(int[] dane)
    {
        double srednia;
        srednia = (double)ObliczSume(dane)/dane.Length;
        return srednia;
    }

    static int ZnajdzMaksimum(int[] dane)
    {
        int max = -1;
        foreach (int item in dane)
        {
            if(item>max)
                max = item;
        }

        return max;
    }

    static int[] KopiujTablice(int[] dane)
    {
        int[] kopia = dane;
        return kopia;
    }
}