using System;

namespace AirportSystem
{
    public class Flight
    {
        public string FlightNumber { get; }
        public string Origin { get; }
        public string Destination { get; }
        public DateTime Departure { get; }

        public Flight(string flightNumber, string origin, string destination, DateTime departure)
        {
            if (string.IsNullOrWhiteSpace(flightNumber))
                throw new ArgumentException("Flight number cannot be empty.", nameof(flightNumber));

            if (string.IsNullOrWhiteSpace(origin))
                throw new ArgumentException("Origin cannot be empty.", nameof(origin));

            if (string.IsNullOrWhiteSpace(destination))
                throw new ArgumentException("Destination cannot be empty.", nameof(destination));

            FlightNumber = flightNumber.Trim().ToUpperInvariant();
            Origin = origin.Trim();
            Destination = destination.Trim();
            Departure = departure;
        }

        public override string ToString()
        {
            return FlightNumber + ": " + Origin + " to " + Destination
                + " at " + Departure.ToString("yyyy-MM-dd HH:mm");
        }
    }
}