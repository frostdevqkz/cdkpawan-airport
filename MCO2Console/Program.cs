using System;

namespace AirportSystem
{
    class Program
    {
        static readonly Flight CurrentFlight =
            new Flight("CK101", "Kidapawan", "Davao", DateTime.Today.AddHours(18));

        static readonly MyMap<Booking> Bookings = new MyMap<Booking>(31);
        static readonly MySet<string> RegisteredPassports = new MySet<string>(50);
        static readonly MySet<string> CheckedInPassports = new MySet<string>(50);
        static readonly MyQueue<Passenger> Security = new MyQueue<Passenger>(20);
        static readonly MyPriorityQueue<Passenger> Standby = new MyPriorityQueue<Passenger>(15);
        static readonly MyStack<Baggage> Hold = new MyStack<Baggage>(10);

        static void Main()
        {
            bool run = true;

            while (run)
            {
                Menu();
                string? choice = Console.ReadLine()?.Trim();
                Console.WriteLine();

                try
                {
                    run = Handle(choice);
                }
                catch (InvalidOperationException e)
                {
                    Console.WriteLine("Error: " + e.Message);
                }
                catch (ArgumentException e)
                {
                    Console.WriteLine("Invalid input: " + e.Message);
                }

                Console.WriteLine();
            }

            Console.WriteLine("Thank you for using CdKpawan Airline.");
        }

        static void Menu()
        {
            Console.WriteLine("=== CdKpawan Airline: Airport Passenger System ===");
            Console.WriteLine("Flight: " + CurrentFlight);
            Console.WriteLine("1. Register booking");
            Console.WriteLine("2. Check in passenger (to security line)");
            Console.WriteLine("3. Process next at security");
            Console.WriteLine("4. Add standby passenger");
            Console.WriteLine("5. Board next standby passenger");
            Console.WriteLine("6. Load baggage");
            Console.WriteLine("7. Unload baggage");
            Console.WriteLine("8. Look up booking by PNR");
            Console.WriteLine("9. View status");
            Console.WriteLine("10. Show registered passengers not yet checked in");
            Console.WriteLine("0. Exit");
            Console.Write("Choice: ");
        }

        static bool Handle(string? choice)
        {
            switch (choice)
            {
                case "1":
                    RegisterBooking();
                    break;
                case "2":
                    CheckIn();
                    break;
                case "3":
                    Console.WriteLine("Cleared security: " + Security.Dequeue());
                    break;
                case "4":
                    AddStandby();
                    break;
                case "5":
                    Console.WriteLine("Boarding: " + Standby.Dequeue());
                    break;
                case "6":
                    LoadBaggage();
                    break;
                case "7":
                    Console.WriteLine("Unloaded: " + Hold.Pop());
                    break;
                case "8":
                    Console.WriteLine(FindBooking(ReadPnr()));
                    break;
                case "9":
                    Status();
                    break;
                case "10":
                    ShowNotCheckedIn();
                    break;
                case "0":
                    return false;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

            return true;
        }

        // ---------------- Actions ----------------

        // Map: PNR -> Booking.  Set: unique registered passports.
        static void RegisterBooking()
        {
            string name = ReadText("Passenger name: ");
            string passport = ReadText("Passport number: ");
            LoyaltyTier tier = ReadTier();
            string pnr = ReadText("PNR code: ");

            Passenger passenger = new Passenger(name, passport, tier);
            Booking booking = new Booking(pnr, passenger, CurrentFlight);

            if (Bookings.ContainsKey(booking.Pnr))
                throw new InvalidOperationException("PNR " + booking.Pnr + " already exists.");

            if (RegisteredPassports.Contains(passenger.PassportNumber))
                throw new InvalidOperationException("Passport " + passenger.PassportNumber + " is already registered.");

            if (RegisteredPassports.IsFull)
                throw new InvalidOperationException("Booking limit reached.");

            Bookings.Put(booking.Pnr, booking);
            RegisteredPassports.Add(passenger.PassportNumber);
            Console.WriteLine("Booking registered: " + booking);
        }

        // Map lookup -> Set duplicate check -> Queue
        static void CheckIn()
        {
            Booking booking = FindBooking(ReadPnr());

            if (Security.IsFull)
                throw new InvalidOperationException("Security line is full.");

            RecordCheckIn(booking.Passenger);
            Security.Enqueue(booking.Passenger);
            Console.WriteLine(booking.Passenger.Name + " checked in and joined the security line.");
        }

        // Map lookup -> Set duplicate check -> Priority Queue (ranked by tier)
        static void AddStandby()
        {
            Booking booking = FindBooking(ReadPnr());

            if (Standby.IsFull)
                throw new InvalidOperationException("Standby list is full.");

            RecordCheckIn(booking.Passenger);
            Standby.Enqueue(booking.Passenger, (int)booking.Passenger.Tier);
            Console.WriteLine(booking.Passenger.Name + " added to standby as " + booking.Passenger.Tier + ".");
        }

        // Map lookup -> Set check -> Stack
        static void LoadBaggage()
        {
            Booking booking = FindBooking(ReadPnr());

            if (!CheckedInPassports.Contains(booking.Passenger.PassportNumber))
                throw new InvalidOperationException("Passenger must check in before loading baggage.");

            string tag = ReadText("Baggage tag: ");
            double weight = ReadWeight();

            Hold.Push(new Baggage(tag, weight, booking.Pnr));
            Console.WriteLine("Baggage loaded.");
        }

        static void Status()
        {
            Console.WriteLine("Bookings      : " + Bookings.Count
                + (Bookings.IsEmpty ? "" : " | PNRs: " + string.Join(", ", Bookings.Keys())));
            Console.WriteLine("Checked in    : " + CheckedInPassports.Count + "/" + CheckedInPassports.Capacity);
            Console.WriteLine("Security line : " + Security.Count + "/" + Security.Capacity
                + " | next: " + (Security.IsEmpty ? "none" : Security.Peek().ToString()));
            Console.WriteLine("Standby list  : " + Standby.Count + "/" + Standby.Capacity
                + " | next: " + (Standby.IsEmpty ? "none" : Standby.Peek().ToString()));
            Console.WriteLine("Baggage stack : " + Hold.Count + "/" + Hold.Capacity
                + " | top: " + (Hold.IsEmpty ? "none" : Hold.Peek().ToString()));
        }

        // Set operation: registered minus checked in
        static void ShowNotCheckedIn()
        {
            MySet<string> pending = RegisteredPassports.Difference(CheckedInPassports);

            if (pending.IsEmpty)
            {
                Console.WriteLine("Everyone registered has checked in.");
                return;
            }

            Console.WriteLine("Not yet checked in (passport numbers):");
            foreach (string passport in pending.ToArray())
                Console.WriteLine(" - " + passport);
        }

        // ---------------- Helpers ----------------

        static Booking FindBooking(string pnr)
        {
            if (!Bookings.TryGet(pnr, out Booking booking))
                throw new InvalidOperationException("No booking found for PNR " + pnr + ".");

            return booking;
        }

        // The Set enforces one check-in per passport
        static void RecordCheckIn(Passenger passenger)
        {
            if (CheckedInPassports.Contains(passenger.PassportNumber))
                throw new InvalidOperationException("Passport " + passenger.PassportNumber + " has already checked in.");

            if (CheckedInPassports.IsFull)
                throw new InvalidOperationException("Check-in limit reached.");

            CheckedInPassports.Add(passenger.PassportNumber);
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? text = Console.ReadLine()?.Trim();

                if (!string.IsNullOrEmpty(text))
                    return text;

                Console.WriteLine("Input cannot be empty.");
            }
        }

        static string ReadPnr()
        {
            return ReadText("PNR code: ").ToUpperInvariant();
        }

        static LoyaltyTier ReadTier()
        {
            while (true)
            {
                Console.Write("Tier (0 Basic, 1 Silver, 2 Gold, 3 Platinum): ");

                if (int.TryParse(Console.ReadLine(), out int tier) && tier >= 0 && tier <= 3)
                    return (LoyaltyTier)tier;

                Console.WriteLine("Enter a number from 0 to 3.");
            }
        }

        static double ReadWeight()
        {
            while (true)
            {
                Console.Write("Weight in kg: ");

                if (double.TryParse(Console.ReadLine(), out double weight) && weight > 0)
                    return weight;

                Console.WriteLine("Enter a number greater than zero.");
            }
        }
    }
}