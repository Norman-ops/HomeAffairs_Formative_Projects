using System;

namespace StudentGradingApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Prompt for student name
            Console.Write("Enter student name: ");
            string studentName = Console.ReadLine();

            // 2. Prompt for three subject marks with validation
            double mark1 = GetValidMark("Enter mark for Subject 1: ");
            double mark2 = GetValidMark("Enter mark for Subject 2: ");
            double mark3 = GetValidMark("Enter mark for Subject 3: ");

            // 3. Calculations
            double totalMarks = mark1 + mark2 + mark3;
            double averageMark = totalMarks / 3;

            // 4. Determine Result (Rule: Average >= 50 is a PASS)
            string result = (averageMark >= 50) ? "PASS" : "FAIL";

            // 5. Display Results in the specified format
            Console.WriteLine("\n===== STUDENT RESULTS =====");
            Console.WriteLine($"Student Name: {studentName}");
            Console.WriteLine($"Total Marks: {totalMarks}");

            // Format average to use a comma as a decimal separator as seen in the screenshot
            Console.WriteLine($"Average Marks: {averageMark:N1}");

            Console.WriteLine($"Result: {result}");

            // Display current date and time
            Console.WriteLine($"Result Issued At: {DateTime.Now:dd MMM yyyy HH:mm:ss}");

            // Exit prompt
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // Helper method to validate that marks are numeric values
        static double GetValidMark(string prompt)
        {
            double mark;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out mark))
                {
                    return mark;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a numeric value.");
                }
            }
        }
    }
}