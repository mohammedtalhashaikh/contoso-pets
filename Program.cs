// Setup
Random random = new Random();
int maxPets = 6;
string[,] ourAnimals = new string[maxPets, 6];
string[] petCharacteristics = { "ID #: ", "Species: ", "Age: ", "Nickname: ", "Physical description: ", "Personality: " };

// Input variables
string? readResult;
string menuSelection = "";

// === Initial Data Setup ===
void AssignAnimalDetails(int i)
{
    string species, id, age, physical, personality, nickname;

    switch (i)
    {
        case 0:
            species = "dog"; id = "P089"; age = "2";
            physical = "medium sized cream colored female golden retriever weighing about 65 pounds. housebroken.";
            personality = "loves to have her belly rubbed and likes to chase her tail. gives lots of kisses.";
            nickname = "lola";
            break;
        case 1:
            species = "dog"; id = "D7645"; age = "9";
            physical = "large reddish-brown male golden retriever weighing about 85 pounds. housebroken.";
            personality = "loves to have his ears rubbed when he greets you. loves doggy hugs.";
            nickname = "loki";
            break;
        case 2:
            species = "cat"; id = "C733"; age = "1";
            physical = "small white female weighing about 8 pounds. litter box trained.";
            personality = "friendly";
            nickname = "Puss";
            break;
        case 3:
            species = "cat"; id = "L987"; age = "?";
            physical = ""; personality = ""; nickname = "";
            break;
        default:
            species = id = age = physical = personality = nickname = "";
            break;
    }

    ourAnimals[i, 0] = petCharacteristics[0] + id;
    ourAnimals[i, 1] = petCharacteristics[1] + species;
    ourAnimals[i, 2] = petCharacteristics[2] + age;
    ourAnimals[i, 3] = petCharacteristics[3] + nickname;
    ourAnimals[i, 4] = petCharacteristics[4] + physical;
    ourAnimals[i, 5] = petCharacteristics[5] + personality;
}

for (int i = 0; i < 4; i++)
{
    AssignAnimalDetails(i);
}

// === Functions ===

void DisplayAllPets()
{
    Console.Clear();
    Console.WriteLine("=====================================");
    Console.WriteLine("       🐾 List of All Pets           ");
    Console.WriteLine("=====================================\n");

    bool anyPet = false;

    for (int i = 0; i < maxPets; i++)
    {
        if (!string.IsNullOrWhiteSpace(ourAnimals[i, 0]))
        {
            anyPet = true;
            Console.WriteLine($"--- Pet #{i + 1} ---");
            for (int j = 0; j < 6; j++)
            {
                Console.WriteLine(ourAnimals[i, j]);
            }
            Console.WriteLine();
        }
    }

    if (!anyPet)
    {
        Console.WriteLine("⚠️  No pets currently in the shelter.");
    }

    Console.WriteLine("Press Enter to return to the main menu...");
    Console.ReadLine();
}

int CountPets()
{
    int petCount = 0;
    for (int i = 0; i < maxPets; i++)
    {
        if (!string.IsNullOrWhiteSpace(ourAnimals[i, 0]))
        {
            petCount++;
        }
    }

    Console.WriteLine($"\nWe currently have {petCount} pets. We can accept {maxPets - petCount} more.\n");
    return petCount;
}

int GetEmptyPetSlot()
{
    for (int i = 0; i < maxPets; i++)
    {
        if (string.IsNullOrWhiteSpace(ourAnimals[i, 0]))
        {
            return i;
        }
    }

    return -1;
}

void AddNewPet()
{
    Console.Clear();
    Console.WriteLine("=====================================");
    Console.WriteLine("       🐾 Enter New Pet Details      ");
    Console.WriteLine("=====================================\n");

    int emptySlot = GetEmptyPetSlot();

    if (emptySlot == -1)
    {
        Console.WriteLine("❌ Sorry, the shelter is currently full.");
        return;
    }

    for (int i = 1; i < petCharacteristics.Length; i++) // Skip ID
    {
        string label = petCharacteristics[i].TrimEnd(':', ' ');
        string input = "";
        bool isValid = false;

        do
        {
            Console.Write($"Enter {label}: ");
            input = Console.ReadLine()?.Trim() ?? "";

            switch (i)
            {
                case 1: // Species
                    if (string.IsNullOrWhiteSpace(input) || !(input.ToLower() == "dog" || input.ToLower() == "cat"))
                        Console.WriteLine("⚠️  Please enter a valid species: 'dog' or 'cat'.");
                    else
                        isValid = true;
                    break;

                case 2: // Age
                    if (string.IsNullOrWhiteSpace(input))
                    {
                        Console.WriteLine("ℹ️  Age is unknown, leaving it blank.");
                        input = "?";
                        isValid = true;
                    }
                    else if (int.TryParse(input, out int age) && age >= 0)
                        isValid = true;
                    else
                        Console.WriteLine("⚠️  Please enter a valid non-negative number for age.");
                    break;

                case 3: // Nickname
                case 4: // Physical description
                case 5: // Personality
                    if (string.IsNullOrWhiteSpace(input))
                    {
                        Console.WriteLine($"ℹ️  {label} left blank (can be updated later).");
                        input = "";
                    }
                    isValid = true;
                    break;
            }

        } while (!isValid);

        ourAnimals[emptySlot, i] = petCharacteristics[i] + input;
    }

    // Generate unique ID
    char letter = (char)random.Next(65, 91); // 'A' to 'Z'
    int number = random.Next(0, 1000);       // 000 - 999
    string generatedID = $"{letter}{number:D3}";
    ourAnimals[emptySlot, 0] = petCharacteristics[0] + generatedID;

    Console.WriteLine("\n✅ Your pet has been successfully added to the shelter!");

    // Show pet details right after entry
    Console.WriteLine("\n--- 🐶 New Pet Details ---");
    for (int j = 0; j < 6; j++)
    {
        Console.WriteLine(ourAnimals[emptySlot, j]);
    }
}

void SelectAction(int selected)
{
    switch (selected)
    {
        case 1:
            DisplayAllPets();
            break;
        case 2:
            int petCount = CountPets();
            if (petCount >= maxPets)
            {
                Console.WriteLine("🚫 The shelter is full. Cannot add more pets.");
                Console.WriteLine("Press Enter to return to the main menu...");
                Console.ReadLine();
                break;
            }

            string addAnother = "y";
            while (addAnother == "y" && petCount < maxPets)
            {
                AddNewPet();
                petCount = CountPets();

                if (petCount < maxPets)
                {
                    Console.Write("\nWould you like to add another pet? (y/n): ");
                    string? input = Console.ReadLine()?.Trim().ToLower();
                    addAnother = (input == "y") ? "y" : "n";
                }
                else
                {
                    Console.WriteLine("\n🚫 Shelter is now full. No more pets can be added.");
                    break;
                }
            }

            Console.WriteLine("Returning to main menu...");
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
            break;
        case 3:
        case 4:
            Console.WriteLine("🚧 Challenge feature under development.");
            break;
        default:
            Console.WriteLine("⚠️  Invalid or unimplemented option.");
            break;
    }
}

// === Main Menu Loop ===
do
{
    Console.Clear();
    Console.WriteLine("=====================================");
    Console.WriteLine("     🐶 Contoso PetFriends App       ");
    Console.WriteLine("=====================================\n");

    Console.WriteLine(" 1. List all of our current pet information");
    Console.WriteLine(" 2. Add a new animal friend to the shelter pets");
    Console.WriteLine(" 3. Ensure animal ages and physical descriptions are complete");
    Console.WriteLine(" 4. Ensure animal nicknames and personality descriptions are complete");
    Console.WriteLine(" 5. Edit an animal’s age");
    Console.WriteLine(" 6. Edit an animal’s personality description");
    Console.WriteLine(" 7. Display all cats with a specified characteristic");
    Console.WriteLine(" 8. Display all dogs with a specified characteristic");
    Console.WriteLine(" Type 'exit' to close the application\n");

    Console.Write("Select an option: ");
    readResult = Console.ReadLine();
    if (readResult?.ToLower() == "exit") break;

    if (int.TryParse(readResult, out int selection))
    {
        SelectAction(selection);
    }
    else
    {
        Console.WriteLine("Invalid input. Press Enter to try again.");
        Console.ReadLine();
    }

} while (true);

Console.WriteLine("👋 Thank you for using Contoso PetFriends. Goodbye!");
