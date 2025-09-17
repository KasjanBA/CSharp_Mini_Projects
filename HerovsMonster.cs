using System;

class SimpleBattle
{
    static void Main()
    {
        int hpBohatera = 10;
        int hpPotwora = 10;
        Random dmg = new Random();

        Console.WriteLine("Rozpoczyna się walka!");

        while (hpBohatera > 0 && hpPotwora > 0)
        {
            int dmgBohatera = dmg.Next(1, 11);
            int dmgPotwora = dmg.Next(1, 11);

            hpPotwora -= dmgBohatera;
            Console.WriteLine($"Bohater zadał {dmgBohatera} obrażeń potworowi. HP potwora: {hpPotwora}");
            if (hpPotwora <= 0)
            {
                Console.WriteLine("Bohater wygrał!");
                break;
            }

            hpBohatera -= dmgPotwora;
            Console.WriteLine($"Potwór zadał {dmgPotwora} obrażeń bohaterowi. HP bohatera: {hpBohatera}");
            if (hpBohatera <= 0)
            {
                Console.WriteLine("Potwór wygrał!");
                break;
            }
        }
    }
}

