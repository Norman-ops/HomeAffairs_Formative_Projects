namespace EmfuleniMunicipalityApp
{
    public class Resident
    {
        // These are called Properties. They store the data for each resident.
        public string Name { get; set; }
        public string Address { get; set; }
        public string AccountNumber { get; set; }
        public double MonthlyUsage { get; set; }

        // This is a Constructor. It lets us create a "Resident" object easily.
        public Resident(string name, string address, string accountNumber, double monthlyUsage)
        {
            Name = name;
            Address = address;
            AccountNumber = accountNumber;
            MonthlyUsage = monthlyUsage;
        }
    }
}