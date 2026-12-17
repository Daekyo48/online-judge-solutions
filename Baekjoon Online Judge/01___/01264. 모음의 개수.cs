class Program
{
    static void Main()
    {
        string input;

        while ((input = Console.ReadLine()) != "#")
        {
            int vowelCount = 0;

            foreach (char character in input.ToLowerInvariant())
            {
                switch (character)
                {
                    case 'a':
                    case 'e':
                    case 'i':
                    case 'o':
                    case 'u':
                        vowelCount++;
                        break;
                }
            }

            Console.WriteLine(vowelCount);
        }
    }
}