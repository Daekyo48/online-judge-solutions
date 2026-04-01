class Program
{
    static void Main()
    {
        int t = int.Parse(Console.ReadLine());

        for (int i = 0; i < t; i++)
        {
            string text = Console.ReadLine();

            Console.Write(text[0]);
            Console.WriteLine(text[^1]);
        }
    }
}
