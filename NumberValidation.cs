using System;

class NumberValidation
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("Wprowadź liczbę między 5 a 10:");
            int number = int.Parse(Console.ReadLine() ?? "0");

            if (number >= 5 && number <= 10)
            {
                Console.WriteLine("Liczba została zaakceptowana.");
                break;
            }
            else
            {
                Console.WriteLine("Liczba jest poza zakresem.");
                continue;
            }
        }
    }
}
