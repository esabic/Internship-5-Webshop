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

        public static Guid? ReadId(string prompt, string abortQuestion)
        {
            while(true)
            {
                Console.Write($"\n{prompt}: ");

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
