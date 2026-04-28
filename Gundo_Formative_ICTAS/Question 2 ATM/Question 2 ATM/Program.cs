using System;

namespace SimpleATM
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== CTU SIMPLE ATM SYSTEM =====");
            Console.WriteLine();

            // 1. Capture User Name
            Console.WriteLine("HI , WHAT IS YOUR NAME?");
            string name = Console.ReadLine();

            Console.WriteLine();
            Console.WriteLine($"WELCOME {name.ToUpper()}!");

            // 2. Capture and Validate Account Balance
            double balance = GetValidInput("Enter account balance: ");

            // 3. Capture and Validate Withdrawal Amount
            double withdrawal = GetValidInput("Enter withdrawal amount: ");

            // 4. Perform Calculation and Check for Sufficient Funds
            if (withdrawal <= balance)
            {
                double updatedBalance = balance - withdrawal;

                // 5. Display Transaction Results
                Console.WriteLine();
                Console.WriteLine("Withdrawal successful!");

                // Format with :N2 to match the decimal output in the screenshot (e.g., ,00)
                Console.WriteLine($"Updated Balance: {updatedBalance:N2}");

                // Display current timestamp
                Console.WriteLine($"Transaction Time: {DateTime.Now:dd MMM yyyy HH:mm:ss}");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Transaction failed: Insufficient funds.");
            }

            // Keep console open
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // Helper method to ensure the user enters a valid number
        static double GetValidInput(string prompt)
        {
            double value;
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out value))
                {
                    return value;
                }
                Console.WriteLine("Invalid input. Please enter a numeric value.");
            }
        }
    }
}