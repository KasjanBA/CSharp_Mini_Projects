using System;

class GradeCalculator
{
    static void Main()
    {
        int wynik = 0;
        string message = wynik >= 90 ? "Celujący"
                      : wynik >= 80 ? "Bardzo dobry"
                      : wynik >= 70 ? "Dobry"
                      : wynik >= 60 ? "Dostateczny"
                      : "Niedostateczny";

        Console.WriteLine($"Twoja Ocena: {message}, masz {wynik} pkt.");
    }
}
