using System;

class PrimeNumbersChecker
{
    static void Main()
    {
        for (int i = 2; i <= 100; i++)
        {
            bool isPrime = true;
            for (int j = 2; j <= Math.Sqrt(i); j++)
            {
                if (i % j == 0)
                {
                    isPrime = false;
                    Console.WriteLine($"{i} To nie jest liczba Pierwsza");
                    break; 
                }
            }
            if (isPrime)
            {
                Console.WriteLine($"{i} To jest liczba Pierwsza");
            }
        }
    }
}
