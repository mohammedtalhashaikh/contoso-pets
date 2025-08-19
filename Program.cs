// Setup
using System.Diagnostics;
Random random = new Random();
int maxPets = 6;
string[,] ourAnimals = new string[maxPets, 6];
string[] petCharacteristics = { "ID #: ", "Species: ", "Age: ", "Nickname: ", "Physical description: ", "Personality: " };

string[] catDescriptions = new string[]
{
    "small white female with green eyes and short silky fur",
    "sleek black male with a shiny coat and piercing amber eyes",
    "fluffy gray tabby with striped fur and a bushy tail",
    "orange female kitten with a tiny frame and bright blue eyes",
    "long-haired calico cat with a mix of black, orange, and white fur"
};

string[] dogDescriptions = new string[]
{
    "large golden retriever with a cream coat and friendly eyes",
    "medium-sized black Labrador with a muscular build and short fur",
    "small tan Chihuahua with upright ears and a curled tail",
    "brown and white Beagle with floppy ears and a keen nose",
    "fluffy white Pomeranian with a puffy tail and big round eyes"
};

string[] catNicknames = { "Whiskers", "Luna", "Shadow", "Mochi", "Salem" };
string[] catPersonalities = {
    "A curious adventurer who loves climbing shelves and watching birds from the window.",
    "A calm and affectionate soul who enjoys quiet cuddles and moonlight naps.",
    "A sneaky explorer who disappears into corners and pounces when you least expect it.",
    "A sweet and playful kitten who follows you everywhere and loves string toys.",
    "Mysterious and independent, often perched in high places like a little guardian."
};

string[] dogNicknames = { "Buddy", "Daisy", "Max", "Coco", "Rocky" };
string[] dogPersonalities = {
    "A loyal companion who sticks by your side and wags at every greeting.",
    "Energetic and cheerful, always ready for a game of fetch or a belly rub.",
    "Protective and smart, barks at strangers but melts for treats.",
    "Gentle and friendly, loves kids and long naps in the sun.",
    "Adventurous and fearless, leads every walk with confidence and a wagging tail."
};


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
            physical = "tbd"; personality = "tbd"; nickname = "tbd";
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
                        input = "tbd";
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

void AddMissingAgeAndDescription()
{
    Console.Clear();
    Console.WriteLine("==============================================");
    Console.WriteLine(" 🛠 Ensuring Animal Ages and Descriptions Are Complete");
    Console.WriteLine("==============================================\n");

    bool updatesMade = false;

    for (int i = 0; i < maxPets; i++)
    {
        if (string.IsNullOrWhiteSpace(ourAnimals[i, 0]))
            continue; // Skip empty records

        string? speciesData = ourAnimals[i, 1];
        string? ageData = ourAnimals[i, 2];
        string? descriptionData = ourAnimals[i, 4];

        bool isCat = speciesData != null && speciesData.ToLower().Contains("cat");
        bool updatedThisPet = false;

        Console.WriteLine($"🔍 Checking Pet #{i + 1}...");

        // Extract ID for better feedback
        string petId = ourAnimals[i, 0]?.Replace(petCharacteristics[0], "") ?? "Unknown ID";

        // Handle age
        if (string.IsNullOrWhiteSpace(ageData) || ageData.Contains("?"))
        {
            string randomAge = random.Next(0, isCat ? 19 : 13).ToString();
            ourAnimals[i, 2] = petCharacteristics[2] + randomAge;
            Console.WriteLine($"  ➕ Age was missing for pet {petId}. Set to random age: {randomAge}");
            updatedThisPet = true;
        }

        // Handle physical description
        if (string.IsNullOrWhiteSpace(descriptionData) || descriptionData.Contains("tbd"))
        {
            int descriptionIndex = random.Next(0, 5);
            string randomDescription = isCat ? catDescriptions[descriptionIndex] : dogDescriptions[descriptionIndex];
            ourAnimals[i, 4] = petCharacteristics[4] + randomDescription;
            Console.WriteLine($"  📝 Added physical description for pet {petId}: {randomDescription}");
            updatedThisPet = true;
        }

        if (!updatedThisPet)
            Console.WriteLine($"  ✅ No updates needed for pet {petId}.");
        else
            updatesMade = true;

        Console.WriteLine();
    }

    if (updatesMade)
        Console.WriteLine("🎉 All missing ages and descriptions have been updated!");
    else
        Console.WriteLine("✅ All pets already have ages and physical descriptions.");

    Console.WriteLine("\nPress Enter to return to the main menu...");
    Console.ReadLine();
}


void AddMissingNickNameAndPersonality()
{

    Console.Clear();
    Console.WriteLine("==============================================");
    Console.WriteLine(" 🛠 Ensuring Animal Nicknames and Persoality Are Complete");
    Console.WriteLine("==============================================\n");

    bool updatesMade = false;

    for (int i = 0; i < maxPets; i++)
    {
        if (string.IsNullOrWhiteSpace(ourAnimals[i, 0]))
            continue;

        string? animalSpecies = ourAnimals[i, 1];
        string? animalNickName = ourAnimals[i, 3];
        string? animalPersonality = ourAnimals[i, 5];

        bool isCat = animalSpecies != null && animalSpecies.ToLower().Contains("cat");
        bool updatedThisPet = false;

        Console.WriteLine($"🔍 Checking Pet #{i + 1}...");

        //update missing nickname
        string petId = ourAnimals[i, 0]?.Replace(petCharacteristics[0], "") ?? "Unknown ID";
        int nicknameIndex = random.Next(0, 5);

        if (string.IsNullOrWhiteSpace(animalNickName) || animalNickName.Contains("tbd"))
        {
            string nickName = isCat ? catNicknames[nicknameIndex] : dogNicknames[nicknameIndex];
            ourAnimals[i, 3] = petCharacteristics[3] + nickName;
            Console.WriteLine($"  ➕ Nickname was missing for pet {petId}. Assigned a new Nickname : {nickName}");
            updatedThisPet = true;
        }

        //update missing Personality
        if (string.IsNullOrWhiteSpace(animalPersonality) || animalNickName.Contains("tbd"))
        {
            string personality = isCat ? catPersonalities[nicknameIndex] : dogPersonalities[nicknameIndex];
            ourAnimals[i, 5] = petCharacteristics[5] + personality;
            Console.WriteLine($"  ➕ personality was missing for pet {petId}. Assigned a new personality : {personality}");
            updatedThisPet = true;
        }
        if (!updatedThisPet)
            Console.WriteLine($"  ✅ No updates needed for pet {petId}.");
        else
            updatesMade = true;

        Console.WriteLine();
    }

    if (updatesMade)
        Console.WriteLine("🎉 All missing nicknames and personalities have been updated!");
    else
        Console.WriteLine("✅ All pets already have nickname and personality.");

    Console.WriteLine("\nPress Enter to return to the main menu...");
    Console.ReadLine();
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
            break;
        case 3:
            AddMissingAgeAndDescription();
            break;
        case 4:
            AddMissingNickNameAndPersonality();
            break;
        default:
            Console.WriteLine("⚠️  Invalid or unimplemented option.");
            break;
    }
    Console.WriteLine("Returning to main menu...");
    Console.WriteLine("Press Enter to continue...");
    Console.ReadLine();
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
