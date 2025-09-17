using System;

class WeatherSimulation
{
    static void Main()
    {
        Random random = new Random();
        int celsiusRandom = random.Next(-10, 36);
        int rainRandom = random.Next(0, 2);

        string weather = celsiusRandom < 0 ? "Zimno" :
                         celsiusRandom < 16 ? "Chłodno" :
                         celsiusRandom < 26 ? "Ciepło" : "Gorąco";

        string rain = rainRandom == 0 ? "i nie pada" : "i pada";

        Console.WriteLine($"Temperatura: {celsiusRandom} {weather} - {rain}.");
    }
}
