using System.Globalization;
using Service.Helpers.Constants;

namespace MiniProject.Helpers
{
    public static class ConsoleInput
    {
        public static string ReadString(string message)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (input == null)
            {
                return "";
            }

            return input;
        }

        public static int ReadId(string message)
        {
            Console.Write(message);
            int id;

            while (!int.TryParse(Console.ReadLine(), out id) || id <= 0)
            {
                Console.Write(Messages.WrongIdFormat);
            }

            return id;
        }

        public static int ReadCount(string message)
        {
            Console.Write(message);
            int count;

            while (!int.TryParse(Console.ReadLine(), out count))
            {
                Console.Write(Messages.WrongCountFormat);
            }

            return count;
        }

        public static decimal ReadPrice(string message)
        {
            Console.Write(message);
            decimal price;

            while (!decimal.TryParse(Console.ReadLine()?.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out price))
            {
                Console.Write(Messages.WrongPriceFormat);
            }

            return price;
        }
    }
}