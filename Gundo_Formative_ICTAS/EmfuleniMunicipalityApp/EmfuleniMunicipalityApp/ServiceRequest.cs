namespace EmfuleniMunicipalityApp
{
    public class ServiceRequest
    {
        // We link the request to a specific Resident object here
        public Resident Resident { get; set; }

        public string RequestType { get; set; }
        public int PriorityLevel { get; set; }   // Scale 1 - 5
        public int SeverityLevel { get; set; }   // Scale 1 - 10
        public int ResolutionHours { get; set; }

        // Constructor to set up the request
        public ServiceRequest(Resident resident, string type, int priority, int severity, int hours)
        {
            Resident = resident;
            RequestType = type;
            PriorityLevel = priority;
            SeverityLevel = severity;
            ResolutionHours = hours;
        }
    }
}