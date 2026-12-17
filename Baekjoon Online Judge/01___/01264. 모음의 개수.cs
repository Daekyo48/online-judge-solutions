class Program
{
    static void Main()
    {
        string input;

        while ((input = Console.ReadLine()) != "#")
        {
            int vowelCount = 0;

            foreach (char character in input)
            {
                if ("aeiouAEIOU".IndexOf(character) != -1)
                {
                    vowelCount++;
                }
            }

            Console.WriteLine(vowelCount);
        }
    }
}
