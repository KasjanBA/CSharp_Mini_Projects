using System;

class TernaryPermission
{
    static void Main()
    {
        string permission = "Admin|Manager";
        int level = 55;

        string message = (permission.Contains("Admin") && level > 55) ? "Welcome Super Admin!"
                       : (permission.Contains("Admin") && level <= 55) ? "Welcome Admin!"
                       : (permission.Contains("Manager") && level > 20) ? "Contact an Admin for access."
                       : (permission.Contains("Manager") && level <= 20) ? "You do not have sufficient privileges."
                       : (!permission.Contains("Admin") && !permission.Contains("Manager")) ? "You do not have sufficient privileges."
                       : "";

        Console.WriteLine(message);
    }
}