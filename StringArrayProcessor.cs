using System;

class StringArrayProcessor
{
    static void Main()
    {
        string[] myStrings = new string[2] {
            "I like pizza. I like roast chicken. I like salad",
            "I like all three of the menu choices."
        };

        foreach (string s in myStrings)
        {
            int periodLocation = s.IndexOf('.');
            int startIndex = 0;
            while (periodLocation != -1)
            {
                Console.WriteLine(s.Substring(startIndex, periodLocation - startIndex).Trim());
                startIndex = periodLocation + 1;
                periodLocation = s.IndexOf('.', startIndex);
            }
        }
    }
}
