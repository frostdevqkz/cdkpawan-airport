using System;

namespace AirportSystem
{
    class Program
    {
        static readonly string[] Tiers = { "Basic", "Silver", "Gold", "Platinum" };
        static readonly MyQueue<string> Security = new MyQueue<string>(20);
        static readonly MyStack<string> Baggage = new MyStack<string>(10);
        static readonly MyPriorityQueue<string> Standby = new MyPriorityQueue<string>(15);

        static void Main()
        {
            bool run = true;

            while (run)
            {
                Menu();
                string choice = Console.ReadLine()?.Trim();
                Console.WriteLine();

                try
                {
                    run = Handle(choice);
                }
                catch (InvalidOperationException e)
                {
                    Console.WriteLine("Error: " + e.Message);
                }

                Console.WriteLine();
            }

            Console.WriteLine("Thank you for using CdKpawan Airport.");
        }

        static void Menu()
        {
            Console.WriteLine("=== CdKpawan Airport ===");
            Console.WriteLine("1. Add passenger to security line");
            Console.WriteLine("2. Process next at security");
            Console.WriteLine("3. Load baggage");
            Console.WriteLine("4. Unload baggage");
            Console.WriteLine("5. Add standby passenger");
            Console.WriteLine("6. Board next standby passenger");
            Console.WriteLine("7. View status");
            Console.WriteLine("0. Exit");
            Console.Write("Choice: ");
        }

        static bool Handle(string choice)
        {
            switch (choice)
            {
                case "1":
                    Security.Enqueue(ReadText("Passenger name: "));
                    Console.WriteLine("Added to security line.");
                    break;
                case "2":
                    Console.WriteLine("Cleared security: " + Security.Dequeue());
                    break;
                case "3":
                    Baggage.Push(ReadText("Baggage tag: "));
                    Console.WriteLine("Baggage loaded.");
                    break;
                case "4":
                    Console.WriteLine("Unloaded: " + Baggage.Pop());
                    break;
                case "5":
                    AddStandby();
                    break;
                case "6":
                    Console.WriteLine("Boarding: " + Standby.Dequeue());
                    break;
                case "7":
                    Status();
                    break;
                case "0":
                    return false;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

            return true;
        }

        static void AddStandby()
        {
            string name = ReadText("Passenger name: ");
            int tier = ReadTier();
            Standby.Enqueue(name + " [" + Tiers[tier] + "]", tier);
            Console.WriteLine("Added to standby list.");
        }

        static void Status()
        {
            Console.WriteLine("Security line : " + Security.Count + "/" + Security.Capacity
                + " | next: " + (Security.IsEmpty ? "none" : Security.Peek()));
            Console.WriteLine("Baggage stack : " + Baggage.Count + "/" + Baggage.Capacity
                + " | top: " + (Baggage.IsEmpty ? "none" : Baggage.Peek()));
            Console.WriteLine("Standby list  : " + Standby.Count + "/" + Standby.Capacity
                + " | next: " + (Standby.IsEmpty ? "none" : Standby.Peek()));
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Console.ReadLine()?.Trim();

                if (!string.IsNullOrEmpty(text))
                    return text;

                Console.WriteLine("Input cannot be empty.");
            }
        }

        static int ReadTier()
        {
            while (true)
            {
                Console.Write("Tier (0 Basic, 1 Silver, 2 Gold, 3 Platinum): ");

                if (int.TryParse(Console.ReadLine(), out int tier) && tier >= 0 && tier < Tiers.Length)
                    return tier;

                Console.WriteLine("Enter a number from 0 to 3.");
            }
        }
    }
}