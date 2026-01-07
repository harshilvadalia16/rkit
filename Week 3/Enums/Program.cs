using System;

namespace EnumExample
{
    public enum TrafficLight : byte
    {
        Red,
        Yellow,
        Green
    }
    public enum Priority : byte      //custom values enum
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Critical = 4
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Basic enum usage
            TrafficLight currentLight = TrafficLight.Red;
            Console.WriteLine($"Current traffic light: {currentLight}");

            // Using enum in switch statement
            CheckTrafficLight(currentLight);

            // Cycling through enum values
            Console.WriteLine("\nCycling through traffic lights:");
            foreach (TrafficLight light in Enum.GetValues<TrafficLight>())
            {
                Console.WriteLine($"- {light}");
            }

            // Enum with custom values
            Console.WriteLine("\nPriority levels:");
            Priority taskPriority = Priority.High;
            Console.WriteLine($"Task priority: {taskPriority} (Value: {(int)taskPriority})");

            // Converting string to enum
            string userInput = "Medium";
            if (Enum.TryParse<Priority>(userInput, out Priority parsedPriority))
            {
                Console.WriteLine($"Parsed priority: {parsedPriority}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static void CheckTrafficLight(TrafficLight light)
        {
            switch (light)
            {
                case TrafficLight.Red:
                    Console.WriteLine("STOP!");
                    break;
                case TrafficLight.Yellow:
                    Console.WriteLine("CAUTION!");
                    break;
                case TrafficLight.Green:
                    Console.WriteLine("GO!");
                    break;
                default:
                    Console.WriteLine("Unknown light state");
                    break;
            }
        }
    }
}