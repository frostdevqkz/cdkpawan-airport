using System;

namespace AirportSystem
{
    public class Booking
    {
        public string Pnr { get; }
        public Passenger Passenger { get; }
        public Flight Flight { get; }

        public Booking(string pnr, Passenger passenger, Flight flight)
        {
            if (string.IsNullOrWhiteSpace(pnr))
                throw new ArgumentException("PNR cannot be empty.", nameof(pnr));

            Pnr = pnr.Trim().ToUpperInvariant();
            Passenger = passenger ?? throw new ArgumentNullException(nameof(passenger));
            Flight = flight ?? throw new ArgumentNullException(nameof(flight));
        }

        public override string ToString()
        {
            return "PNR " + Pnr + " | " + Passenger + " | " + Flight;
        }
    }
}