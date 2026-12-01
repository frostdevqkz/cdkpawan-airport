using System;

namespace AirportSystem
{
    public class Baggage
    {
        public string Tag { get; }
        public double WeightKg { get; }
        public string OwnerPnr { get; }

        public Baggage(string tag, double weightKg, string ownerPnr)
        {
            if (string.IsNullOrWhiteSpace(tag))
                throw new ArgumentException("Baggage tag cannot be empty.", nameof(tag));

            if (weightKg <= 0)
                throw new ArgumentException("Weight must be greater than zero.", nameof(weightKg));

            if (string.IsNullOrWhiteSpace(ownerPnr))
                throw new ArgumentException("Owner PNR cannot be empty.", nameof(ownerPnr));

            Tag = tag.Trim().ToUpperInvariant();
            WeightKg = weightKg;
            OwnerPnr = ownerPnr.Trim().ToUpperInvariant();
        }

        public override string ToString()
        {
            return Tag + " (" + WeightKg + " kg, PNR " + OwnerPnr + ")";
        }
    }
}