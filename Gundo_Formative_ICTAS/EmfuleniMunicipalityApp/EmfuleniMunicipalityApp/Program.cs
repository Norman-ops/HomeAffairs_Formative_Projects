using System;
using System.Collections.Generic;
using System.Linq;

namespace EmfuleniMunicipalityApp
{
    class Program
    {
        static void Main(string[] args)
        {
            UtilitiesManager manager = new UtilitiesManager();
            List<Resident> residents = new List<Resident>();
            List<ServiceRequest> requests = new List<ServiceRequest>();

            Console.WriteLine("=== Welcome to Emfuleni Municipality Service Desk ===");

            // 1. Gather Resident Details
            Console.Write("How many residents do you want to register? ");
            if (!int.TryParse(Console.ReadLine(), out int resCount)) return;

            for (int i = 0; i < resCount; i++)
            {
                Console.WriteLine($"\n--- Resident {i + 1} ---");
                Console.Write("Name: "); string name = Console.ReadLine();
                Console.Write("Address: "); string addr = Console.ReadLine();
                Console.Write("Account Number: "); string acc = Console.ReadLine();
                Console.Write("Monthly Utility Usage (kWh or litres): ");
                double usage = double.Parse(Console.ReadLine());

                residents.Add(new Resident(name, addr, acc, usage));
            }

            // 2. Gather Service Requests
            Console.Write("\nHow many service requests do you want to log? ");
            if (!int.TryParse(Console.ReadLine(), out int reqCount)) return;

            for (int i = 0; i < reqCount; i++)
            {
                Console.WriteLine($"\n--- Service Request {i + 1} ---");
                Console.Write($"Select resident by number (1 to {residents.Count}): ");
                int resIndex = int.Parse(Console.ReadLine()) - 1;

                Console.Write("Request Type (e.g., Burst Pipe): "); string type = Console.ReadLine();
                Console.Write("Priority Level (1-5): "); int prio = int.Parse(Console.ReadLine());
                Console.Write("Severity Level (1-10): "); int sev = int.Parse(Console.ReadLine());
                Console.Write("Estimated Resolution Hours: "); int hours = int.Parse(Console.ReadLine());

                requests.Add(new ServiceRequest(residents[resIndex], type, prio, sev, hours));
            }

            // 3, 4 & 5. Process and Display Reports
            ServiceRequest highestUrgencyRequest = null;
            int maxScore = -1;

            foreach (var req in requests)
            {
                int score = manager.CalculateUrgencyScore(req);
                manager.GenerateReport(req, score);

                // Track the highest urgency for the final summary
                if (score > maxScore)
                {
                    maxScore = score;
                    highestUrgencyRequest = req;
                }
            }

            // 6. Final Summary
            if (highestUrgencyRequest != null)
            {
                Console.WriteLine("\n==== FINAL MUNICIPAL SUMMARY ====");
                Console.WriteLine($"Highest priority issue: {highestUrgencyRequest.RequestType}");
                Console.WriteLine($"Resident: {highestUrgencyRequest.Resident.Name}");
                Console.WriteLine($"Service Type: {highestUrgencyRequest.RequestType}");
                Console.WriteLine($"Urgency Score: {maxScore}");
                Console.WriteLine($"Adjusted Resolution: {highestUrgencyRequest.ResolutionHours + 2} hours");
                Console.WriteLine($"Household Impact Score: {highestUrgencyRequest.Resident.MonthlyUsage * 0.8:F2}");
            }

            Console.WriteLine("\nThank you for using the Emfuleni Municipality Service Desk.");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}