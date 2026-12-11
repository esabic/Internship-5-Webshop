namespace Webshop.Utils
{
    internal static class InputReader
    {

        public static int ReadInt(string prompt, int minValue, int maxValue)
        {
            while(true)
            {
                Console.Write($"\n{prompt}");
               
                if(int.TryParse( Console.ReadLine(), out int value ) && value >= minValue && value <= maxValue)
                {
                    return value;
                }

                Console.WriteLine($"\nInvalid input! You need to write number between ({minValue}-{maxValue}).\n");
            }
            
        }

        public static string ReadString(string prompt)
        {
            while (true)
            {
                Console.Write($"\n{prompt}");

                var inputValue= Console.ReadLine()?.Trim();

                if(!string.IsNullOrWhiteSpace(inputValue) && inputValue.All(c=>char.IsLetterOrDigit(c) || c==' '))
                {
                    return inputValue;
                }

                Console.WriteLine($"\nInvalid input! Input cannot be empty and must contain only letters and numbers (no special characters).\n");
            }

        }

        public static decimal ReadDecimal(string prompt, decimal min, decimal max)
        {
            while (true)
            {
                Console.Write($"\n{prompt}");

                if (decimal.TryParse(Console.ReadLine(), out decimal value)&&value>min&&value<max)
                {
                    return value;
                }

                Console.WriteLine($"\nInvalid input! You need to write a number in range ({min}-{max}).\n");
            }

        }
        public static Guid? ReadId(string prompt, string abortQuestion)
        {
            while(true)
            {
                Console.Write($"\n{prompt} ");

                if(Guid.TryParse( Console.ReadLine(), out Guid value) )
                {
                    return value;
                }

                Console.WriteLine("\nInvalid input! You need to write id in format (xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx).\n");

                if (QuestionYesNo(abortQuestion))
                {
                    return null;
                }

            }
        }

        public static bool QuestionYesNo(string abortQuestion)
        {
            while (true)
            {
                Console.WriteLine($"\n{abortQuestion} (y/n)?");

                var input = char.ToLower(Console.ReadKey().KeyChar);
                Console.WriteLine();

                if (input == 'y')
                {
                    return true;
                }

                if (input == 'n')
                {
                    return false;
                }

                Console.WriteLine("\nInvalid input! You need to write (y/n).\n");
            }

        }
    }
}
