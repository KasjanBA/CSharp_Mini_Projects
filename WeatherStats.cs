using System;

class WeatherStats
{
    static void Main()
    {
        double[] celsius = { 18.5, 20.3, 22.1, 19.0, 17.5, 21.2, 23.0 };
        double sredniaStopni = 0.0;
        double minLiczba = celsius[0];
        double maxLiczba = celsius[0];
        double powyzejSredniej = 0;

        foreach (double temp in celsius)
        {
            sredniaStopni += temp;
            minLiczba = Math.Min(minLiczba, temp);
            maxLiczba = Math.Max(maxLiczba, temp);
        }

        sredniaStopni /= celsius.Length;

        foreach (double temp in celsius)
        {
            if (temp > sredniaStopni)
            {
                powyzejSredniej++;
            }
        }

        Console.WriteLine($"Średnia temperatura: {sredniaStopni:F1}°C");
        Console.WriteLine($"Minimalna temperatura: {minLiczba:F1}°C");
        Console.WriteLine($"Maksymalna temperatura: {maxLiczba:F1}°C");
        Console.WriteLine($"Dni powyżej średniej: {powyzejSredniej}");
    }
}
