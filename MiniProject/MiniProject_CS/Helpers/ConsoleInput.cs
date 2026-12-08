using System.Globalization;
using Service.Helpers.Constants;
using Service.Helpers.Extensions;

namespace MiniProject.Helpers
{
    public static class ConsoleInput
    {
        public static string ReadText(string message, string errorMessage)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? "";

                if (input.IsEmpty())
                {
                    Console.WriteLine(errorMessage);
                    continue;
                }

                return input;
            }
        }

        public static int ReadId(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
                {
                    Console.WriteLine(Messages.WrongIdFormat);
                    continue;
                }

                return id;
            }
        }

        public static int ReadCount(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (!int.TryParse(Console.ReadLine(), out int count))
                {
                    Console.WriteLine(Messages.WrongCountFormat);
                    continue;
                }

                if (count < 0)
                {
                    Console.WriteLine(Messages.NegativeCount);
                    continue;
                }

                return count;
            }
        }

        public static decimal ReadPrice(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = (Console.ReadLine() ?? "").Replace(',', '.');

                if (!decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price))
                {
                    Console.WriteLine(Messages.WrongPriceFormat);
                    continue;
                }

                if (price < 0)
                {
                    Console.WriteLine(Messages.NegativePrice);
                    continue;
                }

                return price;
            }
        }
    }
}