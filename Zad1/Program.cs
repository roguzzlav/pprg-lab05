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

        string beforeSort = "Przed sortowaniem: ";
        WypiszNaglowek(beforeSort);
        int[] kopia = KopiujTablice(zlotoWTurach);
        WypiszDane(kopia);
        SortowanieBabelkowe(kopia);
        string afterSort = "\nPo sortowaniu:";
        WypiszNaglowek(afterSort);
        WypiszDane(kopia);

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
        int[] kopia = new int[dane.Length];
        for (int i = 0; i < dane.Length; i++)
        {
            kopia[i] = dane[i];
        }
        return kopia;
    }

    static void SortowanieBabelkowe(int[] dane)
    {
        int dlugosc = dane.Length;
        for (int i = 0; i < dlugosc - 1; i++)
        {
            for (int j = 0; j < dlugosc - 1 - i; j++)
            {
                if (dane[j] > dane[j+1])
                {
                    int zamiana;
                    zamiana = dane[j];
                    dane[j] = dane[j+1];
                    dane[j+1] = zamiana;
                }
            }
        }
    }
}