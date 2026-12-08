namespace Service.Helpers.Extensions
{
    public static class StringExtensions
    {
        
        public static bool IsEmpty(this string text)
        {
            return string.IsNullOrWhiteSpace(text);
        }

        
        public static bool ContainsIgnoreCase(this string text, string search)
        {
            if (text == null || search == null)
            {
                return false;
            }

            return text.ToLower().Contains(search.ToLower());
        }

        
        public static bool EqualsIgnoreCase(this string text, string other)
        {
            if (text == null || other == null)
            {
                return false;
            }

            return text.ToLower() == other.ToLower();
        }
        public static bool HasLetter(this string text)
        {
            foreach (char symbol in text)
            {
                if (char.IsLetter(symbol))
                {
                    return true;
                }
            }

            return false;
        }
    }
}