using System;

namespace HomeAffairsDigitalIdentityProcessor
{
    public class CitizenProfile
    {
        // Step 2.2: Properties
        public string FullName { get; set; }
        public string IDNumber { get; set; }
        public int Age { get; private set; }
        public string CitizenshipStatus { get; set; }

        // Step 2.4: The Constructor
        public CitizenProfile(string name, string id, string status)
        {
            FullName = name;
            IDNumber = id;
            CitizenshipStatus = status;
            Age = CalculateAge(id); // Automatically calls the calculation
        }

        // Step 2.5: Age Calculation Method
        private int CalculateAge(string id)
        {
            // Extracts YYMMDD (first 6 digits)
            string yearSubstring = id.Substring(0, 2);
            int yearPart = int.Parse(yearSubstring);

            // Determines the century (1900s or 2000s)
            // We use 26 as the cutoff since the current year is 2026
            int currentYearShort = DateTime.Now.Year % 100;
            int century = (yearPart <= currentYearShort) ? 2000 : 1900;

            int birthYear = century + yearPart;

            // Computes the current age
            return DateTime.Now.Year - birthYear;
        }
    }
}