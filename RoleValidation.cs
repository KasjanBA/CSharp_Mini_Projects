using System;

class RoleValidation
{
    static void Main()
    {
        Console.WriteLine("Wprowadź swoją rolę:");
        string role = Console.ReadLine() ?? "";

        while (true)
        {
            // Poprawione warunki logiczne
            string lowerRole = role.Trim().ToLower();
            if (lowerRole == "administrator" || lowerRole == "menedżer" || lowerRole == "użytkownik")
            {
                Console.WriteLine($"Witaj {role}!");
                break;
            }
            else
            {
                Console.WriteLine("Niepoprawna rola.\nWprowadź rolę jeszcze raz:");
                role = Console.ReadLine() ?? "";
            }
        }
    }
}
