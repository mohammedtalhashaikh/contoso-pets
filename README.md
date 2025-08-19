# Contoso Pets

Contoso Pets is a C# console application designed to assist in placing pets (dogs and cats) into new homes. The app manages pet data, allows users to enter new animals, and provides tools to update and search pet information.

## 📋 Features

- 🐾 Maintain a list of cats and dogs using a multidimensional string array (`ourAnimals`).
- 🐕‍🦺 Store key details such as pet ID, species, age, physical characteristics, personality, and nickname.
- 📄 Display a full list of current pet information.
- ➕ Add new pets to the system with programmatically generated pet IDs.
- ✏️ Edit pet age and personality.
- 🔍 Search for cats or dogs based on specific physical characteristics.
- ✅ Ensure all animals have complete physical and personality descriptions after intake.

## 🧱 Data Structure

The core data storage is a 2D string array named `ourAnimals`, where each row represents a pet and each column stores one of the following attributes:

1. Pet ID #
2. Species (cat or dog)
3. Age (years)
4. Physical characteristics
5. Personality description
6. Nickname

## 🖥️ Main Menu Options

Upon launching, the application displays a menu with the following options:

1. List all of our current pet information.
2. Assign values to the `ourAnimals` array fields (add new pets).
3. Ensure animal ages and physical descriptions are complete.
4. Ensure animal nicknames and personality descriptions are complete.
5. Edit an animal’s age.
6. Edit an animal’s personality description.
7. Display all cats with a specified characteristic.
8. Display all dogs with a specified characteristic.
9. Type `Exit` to close the application.

## 🚀 Getting Started

### Prerequisites

- .NET 6.0 SDK or later
- A code editor like Visual Studio or Visual Studio Code

### Running the Application

1. Clone the repository:
   ```bash
   git clone https://github.com/yourusername/contoso-pets.git
   cd contoso-pets
2. dotnet run
3.  Follow the on-screen prompts to interact with the application.


# 🐶🐱 Example Pet Entry
| Pet ID | Species | Age | Physical Characteristics | Personality | Nickname |
| ------ | ------- | --- | ------------------------ | ----------- | -------- |
| D001   | Dog     | 3   | Brown fur, short tail    | Energetic   | Buddy    |
| C001   | Cat     | 2   | White, blue eyes         | Shy         | Snowy    |
