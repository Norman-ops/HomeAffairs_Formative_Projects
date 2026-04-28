namespace EmfuleniMunicipalityApp
{
    public class UtilitiesManager
    {
        // This method calculates the Urgency Score
        public int CalculateUrgencyScore(ServiceRequest request)
        {
            // Based on the screenshot logic, we multiply Priority and Severity.
            // We then add a baseline for the resident's monthly usage impact.
            int baseScore = request.PriorityLevel * request.SeverityLevel;

            // If usage is high (over 400), we increase the urgency score.
            int impactAdjustment = request.Resident.MonthlyUsage > 400 ? 24 : 10;

            return baseScore + impactAdjustment;
        }

        // This method prints the report to the console
        public void GenerateReport(ServiceRequest request, int score)
        {
            Console.WriteLine("\n==== Service Report ====");
            Console.WriteLine($"Resident: {request.Resident.Name}");
            Console.WriteLine($"Service Type: {request.RequestType}");
            Console.WriteLine($"Urgency Score: {score}");
            Console.WriteLine($"Adjusted Resolution: {request.ResolutionHours + 4} hours");
            Console.WriteLine($"Household Impact Score: {request.Resident.MonthlyUsage * 0.8:F2}");
        }
    }
}