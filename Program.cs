using System;
using System.Collections.Generic;

namespace VendingMachine1
{
    public class Program
    {
        static void Main()
        {
            // list of vending machine options
            List<string> options = new List<string>
            {
                "1. Chips - $1.50",
                "2. Soda - $1.00",
                "3. Candy - $0.75",
                "4. Gum - $0.50"
            };

            DisplayWelcomeMessage();
            while (true)
            {
                DisplayMenu(options);
                int choice = GetUserChoice(options.Count);
                ProcessChoice(choice);

                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();

            }
            // Displays Welcome message
            static void DisplayWelcomeMessage()
            {
                Console.WriteLine("The Choice is Yours");
            }
            // Show vending options
            static void DisplayMenu(List<string> options)
            {
                Console.WriteLine("Availible options");
                for (int i = 0; i < options.Count; i++)
                {
                    Console.WriteLine(options[i]);
                }
                // Gets and validates user input
                static int GetUserChoice(int count)
                {
                    int choice = 0;
                    while (true)
                    {
                        choice++;
                        Console.WriteLine("Please select an option (1-" + " + count + ");
                        Console.ReadKey();
                        if (int.TryParse(Console.ReadLine(), out choice) && choice > 0 && choice <= count)
                        {
                            return choice;

                        }

                         Console.WriteLine("Invalid choice. Please try again.");
                    }
                    // Display the user's choice
                    static void ProcessChoice(int choice)
                    {
                        Console.WriteLine("You selected option " + choice);
                    }
                }
            }
private static void ProcessChoice(int choice)
        {
            throw new NotImplementedException();
        }

        private static int GetUserChoice(int count)
        {
            throw new NotImplementedException();
        }
    }
}
