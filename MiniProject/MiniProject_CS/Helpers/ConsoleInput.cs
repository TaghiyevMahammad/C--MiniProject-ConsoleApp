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
                    ConsolePrinter.Error(errorMessage);
                    continue;
                }

                return input;
            }
        }

        public static string? ReadOptionalText(string message)
        {
            Console.Write(message);
            string input = Console.ReadLine() ?? "";

            if (input.IsEmpty())
            {
                return null;
            }

            return input;
        }

        public static int ReadId(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? "";

                if (IsValidId(input, out int id))
                {
                    return id;
                }
            }
        }

        public static int? ReadOptionalId(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? "";

                if (input.IsEmpty())
                {
                    return null;
                }

                if (IsValidId(input, out int id))
                {
                    return id;
                }
            }
        }

        public static int ReadCount(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? "";

                if (IsValidCount(input, out int count))
                {
                    return count;
                }
            }
        }

        public static int? ReadOptionalCount(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? "";

                if (input.IsEmpty())
                {
                    return null;
                }

                if (IsValidCount(input, out int count))
                {
                    return count;
                }
            }
        }

        public static decimal ReadPrice(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? "";

                if (IsValidPrice(input, out decimal price))
                {
                    return price;
                }
            }
        }

        public static decimal? ReadOptionalPrice(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? "";

                if (input.IsEmpty())
                {
                    return null;
                }

                if (IsValidPrice(input, out decimal price))
                {
                    return price;
                }
            }
        }

        public static bool ReadYesNo(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = (Console.ReadLine() ?? "").Trim().ToLower();

                if (input == "b" || input == "bəli" || input == "beli")
                {
                    return true;
                }

                if (input == "x" || input == "xeyr")
                {
                    return false;
                }

                ConsolePrinter.Error(Messages.WrongYesNo);
            }
        }

        private static bool IsValidId(string input, out int id)
        {
            input = input.Trim();

            if (input.StartsWith("+"))
            {
                id = 0;
                ConsolePrinter.Error(Messages.WrongIdFormat);
                return false;
            }

            if (!int.TryParse(input, out id) || id <= 0)
            {
                ConsolePrinter.Error(Messages.WrongIdFormat);
                return false;
            }

            return true;
        }

        private static bool IsValidCount(string input, out int count)
        {
            input = input.Trim();

            if (input.StartsWith("+"))
            {
                count = 0;
                ConsolePrinter.Error(Messages.WrongCountFormat);
                return false;
            }

            if (!int.TryParse(input, out count))
            {
                ConsolePrinter.Error(Messages.WrongCountFormat);
                return false;
            }

            if (count < 0 || input.StartsWith("-"))
            {
                ConsolePrinter.Error(Messages.NegativeCount);
                return false;
            }

            return true;
        }

        private static bool IsValidPrice(string input, out decimal price)
        {
            input = input.Trim().Replace(',', '.');

            if (input.StartsWith("+"))
            {
                price = 0;
                ConsolePrinter.Error(Messages.WrongPriceFormat);
                return false;
            }

            if (!decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out price))
            {
                ConsolePrinter.Error(Messages.WrongPriceFormat);
                return false;
            }

            if (price < 0 || input.StartsWith("-"))
            {
                ConsolePrinter.Error(Messages.NegativePrice);
                return false;
            }

            if (price == 0)
            {
                ConsolePrinter.Error(Messages.PriceMustBePositive);
                return false;
            }

            return true;
        }
    }
}