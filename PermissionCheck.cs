using System;

class UserPermission
{
    static void Main()
    {
        string permission = "Admin|Manager";
        int level = 55;

        if (permission.Contains("Admin") && level > 55)
        {
            Console.WriteLine("Welcome, Super Admin!");
        }
        else if (permission.Contains("Admin") && level <= 55)
        {
            Console.WriteLine("Welcome, Admin!");
        }
        else if (permission.Contains("Manager") && level >= 20)
        {
            Console.WriteLine("Contact an Admin for access.");
        }
        else if (permission.Contains("Manager") && level < 20)
        {
            Console.WriteLine("You do not have sufficient privileges.");
        }
        else if (!permission.Contains("Admin") && !permission.Contains("Manager"))
        {
            Console.WriteLine("You do not have sufficient privileges.");
        }
    }
}
