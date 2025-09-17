using System;

class AverageGrades
{
    static void Main()
    {
        int[] oceny = { 55, 72, 89, 95, 61, 45, 78, 82, 90 };
        int sumaOcen = 0;
        double sredniaOcen = 0.0;
        int count = 0;

        foreach (int ocena in oceny)
        {
            sumaOcen += ocena;
            if (ocena > 70)
            {
                count++;
            }
        }

        sredniaOcen = sumaOcen / (double)oceny.Length;

        Console.WriteLine($"Liczba ocen powyżej 70: {count}");
        Console.WriteLine($"Suma ocen: {sumaOcen}, Średnia ocen: {sredniaOcen:F2}");

        string message = sredniaOcen >= 75 ? "Grupa ma dobre wyniki"
                       : sredniaOcen >= 50 ? "Grupa ma średnie wyniki"
                       : "Grupa ma słabe wyniki";

        Console.WriteLine(message);
    }
}
