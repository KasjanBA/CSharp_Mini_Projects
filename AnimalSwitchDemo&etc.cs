using System;

class AnimalSwitchDemo
{
    static void Main()
    {
        string animalSpecies = "";
        string animalID = "";
        string animalAge = "";
        string animalPhysicalDescription = "";
        string animalPersonalityDescription = "";
        string animalNickname = "";

        int maxPets = 8;
        string[,] ourAnimals = new string[maxPets, 6];
        int i = 0; // zmienna sterująca switch

        AssignAnimalData(i, out animalSpecies, out animalID, out animalAge,
                         out animalPhysicalDescription, out animalPersonalityDescription, out animalNickname);

        Console.WriteLine($"Species: {animalSpecies}");
        Console.WriteLine($"ID: {animalID}");
        Console.WriteLine($"Age: {animalAge}");
        Console.WriteLine($"Physical: {animalPhysicalDescription}");
        Console.WriteLine($"Personality: {animalPersonalityDescription}");
        Console.WriteLine($"Nickname: {animalNickname}");
    }

    static void AssignAnimalData(int i, out string species, out string id, out string age,
                                 out string physical, out string personality, out string nickname)
    {
        species = ""; id = ""; age = ""; physical = ""; personality = ""; nickname = "";

        switch (i)
        {
            case 0:
                species = "dog";
                id = "d1";
                age = "2";
                physical = "medium sized cream colored female golden retriever weighing about 65 pounds. housebroken.";
                personality = "loves to have her belly rubbed and likes to chase her tail. gives lots of kisses.";
                nickname = "lola";
                break;
            case 1:
                species = "dog";
                id = "d2";
                age = "9";
                physical = "large reddish-brown male golden retriever weighing about 85 pounds. housebroken.";
                personality = "loves to have his ears rubbed when he greets you at the door, or at any time! loves to lean-in and give doggy hugs.";
                nickname = "loki";
                break;
            case 2:
                species = "cat";
                id = "c1";
                age = "3";
                physical = "small black male cat with green eyes.";
                personality = "curious and playful, loves to chase laser pointers.";
                nickname = "whiskers";
                break;
            case 3:
                species = "cat";
                id = "c4";
                age = "?";
                physical = "";
                personality = "";
                nickname = "";
                break;
            default:
                species = ""; id = ""; age = ""; physical = ""; personality = ""; nickname = "";
                break;
        }
    }
}
