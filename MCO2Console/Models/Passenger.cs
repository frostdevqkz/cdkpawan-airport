using System;

namespace AirportSystem
{
    public class Passenger
    {
        public string Name { get; }
        public string PassportNumber { get; }
        public LoyaltyTier Tier { get; }

        public Passenger(string name, string passportNumber, LoyaltyTier tier)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty.", nameof(name));

            if (string.IsNullOrWhiteSpace(passportNumber))
                throw new ArgumentException("Passport number cannot be empty.", nameof(passportNumber));

            Name = name.Trim();
            PassportNumber = passportNumber.Trim().ToUpperInvariant();
            Tier = tier;
        }

        public override string ToString()
        {
            return Name + " [" + Tier + "] (" + PassportNumber + ")";
        }
    }
}