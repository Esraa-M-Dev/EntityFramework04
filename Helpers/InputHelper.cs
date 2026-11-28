using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFramework04.Helpers
{
    public static class InputHelper
    {
        public static string ReadRequired(string message)
        {
            while (true)
            {
                Console.Write(message);

                string input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine("Input cannot be empty. Try again.");
            }
        }

        public static int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);

                string input = Console.ReadLine();

                if (int.TryParse(input, out int result) && result > 0)
                {
                    return result;
                }

                Console.WriteLine("Invalid number. Please try again.");
            }
        }

        public static DateTime ReadDate(string message)
        {
            while (true)
            {
                Console.Write(message);

                string input = Console.ReadLine();

                if (DateTime.TryParse(input, out DateTime result)
                    && result < DateTime.Today)
                {
                    return result;
                }

                Console.WriteLine("Invalid date. Please enter a valid past date.");
            }
        }

        public static T ReadEnum<T>(string message) where T : struct, Enum
        {
            while (true)
            {
                Console.WriteLine(message);

                foreach (T value in Enum.GetValues<T>())
                {
                    Console.WriteLine(
    $"    {Convert.ToInt32(value)}) {value}");
                }

                Console.Write("Choice: ");

                string input = Console.ReadLine();

                if (int.TryParse(input, out int choice)
                    && Enum.IsDefined(typeof(T), choice))
                {
                    return (T)Enum.ToObject(typeof(T), choice);
                }

                Console.WriteLine("Invalid choice. Try again.");
            }
        }

    }
}
