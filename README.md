# RPG Character Arena - C# OOP Practice

## About the Project
This project is a console application developed to demonstrate and practice the core principles of Object-Oriented Programming (OOP) using the C# language. It simulates a basic RPG (Role Playing Game) character arena where different types of characters can be instantiated, perform attacks, and take damage.

## OOP Concepts Demonstrated
This application heavily relies on the four pillars of Object-Oriented Programming:

* **Abstraction:** The base `Karakter` (Character) class is defined as `abstract`. It serves as a blueprint, meaning a generic character cannot be instantiated directly; only specific character types can enter the arena.
* **Inheritance:** Concrete classes such as `Savasci` (Warrior) and `Buyucu` (Mage) inherit common properties (`Isim`, `Can`) and behaviors from the base `Karakter` class.
* **Encapsulation:** Character state variables (Name and Health) are protected from unauthorized external modifications using `protected set`. The logic for taking damage and health depletion is safely handled within the class methods, preventing invalid states (e.g., negative health).
* **Polymorphism:** The `Saldir()` (Attack) method is declared as abstract in the base class and is overridden in the derived classes. This allows the same method call to produce different behaviors based on the specific character type (e.g., a Warrior swings a sword, while a Mage casts a spell).

## Technologies Used
* C#
* .NET (Console Application)

## How to Run
1. Ensure you have the .NET SDK installed on your machine.
2. Clone the repository to your local environment.
3. Open a terminal or command prompt in the project directory.
4. Run the following command:
   ```bash
   dotnet run